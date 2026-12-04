using System;
using CursedCommerce.Core;
using CursedCommerce.Customers;
using CursedCommerce.Upgrades;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CursedCommerce.Visuals
{
    /// <summary>
    /// Polaroid (amélioration) : au comptoir, le bouton PHOTO prend le client en photo (une pellicule). La photo se
    /// développe en quelques secondes — la discussion continue pendant ce temps — puis montre sa vraie forme :
    /// visage ordinaire, créature, personne (pas de reflet), ou image floue « ? » (rare, on ne peut rien conclure).
    /// Le client réagit à la photo (humeur, et certaines entités attaquent aussitôt).
    /// </summary>
    public class PolaroidController : MonoBehaviour
    {
        [SerializeField] private GameController game;

        [Header("Interface")]
        [SerializeField] private Button photoButton;
        [SerializeField] private TMP_Text photoButtonLabel;

        [Tooltip("Cadre de la photo (blanc), caché tant qu'aucune photo n'est prise.")]
        [SerializeField] private GameObject frame;
        [SerializeField] private Image portrait;
        [SerializeField] private Image trueForm;
        [SerializeField] private TMP_Text questionMark;
        [SerializeField] private TMP_Text caption;

        /// <summary>Client à photographier (celui du comptoir) ; fourni par le comptoir.</summary>
        public Func<Customer> CurrentCustomer { get; set; }

        /// <summary>Le client réagit à la photo : humeur, attaque éventuelle (géré par le comptoir).</summary>
        public Action<Customer> Photographed { get; set; }

        private Customer subject;
        private float develop;
        private float developSeconds;
        private bool uncertain;

        private void Start()
        {
            photoButton.onClick.AddListener(TakePhoto);
            frame.SetActive(false);
        }

        private void TakePhoto()
        {
            ShopUpgradeDefinition polaroid = game.OwnedUpgrade(ShopUpgradeKind.Polaroid);
            Customer customer = CurrentCustomer?.Invoke();
            if (polaroid == null || customer == null || customer.Boss != null) return;
            if (game.State.films <= 0)
            {
                game.ShowMessage(game.Config.texts.noFilm);
                return;
            }
            game.State.films--;
            CursedCommerce.Core.AudioManager.Play(a => a.cameraShutter);
            subject = customer;
            customer.Photographed = true;
            developSeconds = polaroid.developSeconds;
            develop = 0f;
            uncertain = UnityEngine.Random.value * 100f < polaroid.uncertainChancePercent;

            CustomerTypeDefinition type = customer.Type;
            bool invisible = type.noReflection;
            portrait.sprite = customer.Portrait;
            portrait.enabled = !invisible && customer.Portrait != null;
            trueForm.sprite = type.photoTrueForm;
            trueForm.enabled = !uncertain && !invisible && type.photoTrueForm != null;
            questionMark.gameObject.SetActive(uncertain);
            caption.text = game.Config.texts.photoDeveloping;
            frame.SetActive(true);
            SetDevelop(0f);
            Photographed?.Invoke(customer);
        }

        private void Update()
        {
            ShopUpgradeDefinition polaroid = game.State != null ? game.OwnedUpgrade(ShopUpgradeKind.Polaroid) : null;
            Customer customer = CurrentCustomer?.Invoke();
            bool canShoot = polaroid != null && customer != null && customer.Boss == null && game.IsShopActive;
            if (photoButton.gameObject.activeSelf != (polaroid != null)) photoButton.gameObject.SetActive(polaroid != null);
            photoButton.interactable = canShoot && !customer.Photographed;
            if (polaroid != null) photoButtonLabel.text = string.Format(game.Config.texts.photoButtonFormat, game.State.films);

            // La photo disparaît quand le client change.
            if (frame.activeSelf && customer != subject)
            {
                frame.SetActive(false);
                subject = null;
                return;
            }
            if (subject == null || develop >= 1f) return;
            develop = Mathf.Min(1f, develop + Time.deltaTime / Mathf.Max(0.1f, developSeconds));
            SetDevelop(develop);
            if (develop >= 1f) Finish();
        }

        /// <summary>La photo apparaît peu à peu (sépia pâle → net).</summary>
        private void SetDevelop(float t)
        {
            var sepia = new Color(0.85f, 0.75f, 0.6f, t);
            portrait.color = Color.Lerp(new Color(1f, 1f, 1f, 0f), uncertain ? new Color(0.6f, 0.55f, 0.5f, 0.6f) : sepia, t);
            trueForm.color = new Color(1f, 1f, 1f, t);
            questionMark.alpha = t;
        }

        private void Finish()
        {
            GameTextsCaption();
            if (!uncertain && subject != null && subject.Type.isEntity)
            {
                game.LearnCreature(subject.Type, subject.SeenTells);
                if (game.CampaignDirector != null) game.CampaignDirector.Progress(Campaign.ObjectiveKind.PhotographEntities);
            }
        }

        private void GameTextsCaption()
        {
            var texts = game.Config.texts;
            if (uncertain) caption.text = texts.photoUncertain;
            else if (subject.Type.noReflection) caption.text = texts.photoNobody;
            else if (subject.Type.photoTrueForm != null) caption.text = texts.photoTrueForm;
            else caption.text = texts.photoNormal;
        }
    }
}

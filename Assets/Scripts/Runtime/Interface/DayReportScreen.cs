using System;
using System.Text;
using CursedCommerce.Config;
using CursedCommerce.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CursedCommerce.Interface
{
    /// <summary>Écran du bilan de la journée, affiché le soir avant la nuit.</summary>
    public class DayReportScreen : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private Button continueButton;
        [SerializeField] private TMP_Text continueLabel;

        [SerializeField] private Color gainColor = new Color(0.35f, 0.9f, 0.4f);
        [SerializeField] private Color lossColor = new Color(0.95f, 0.3f, 0.3f);

        private Action onContinue;

        private void Awake()
        {
            continueButton.onClick.AddListener(() => onContinue?.Invoke());
        }

        public void Show(DayReport report, RunState state, GameTexts texts, Action continueAction)
        {
            onContinue = continueAction;
            titleText.text = string.Format(texts.reportTitleFormat, state.day);
            continueLabel.text = texts.reportContinue;

            var body = new StringBuilder();
            body.AppendLine(string.Format(texts.reportSalesFormat, report.Sales, report.SalesRevenue, report.SalesMargin));
            body.AppendLine(string.Format(texts.reportPurchasesFormat, report.Purchases, report.PurchasesSpent));
            body.AppendLine(string.Format(texts.reportBountiesFormat, report.Bounties));
            body.AppendLine(string.Format(texts.reportFinesFormat, report.Fines));
            body.AppendLine(string.Format(texts.reportKillsFormat, report.EntitiesKilled, report.InnocentsKilled));
            body.AppendLine(string.Format(texts.reportLostFormat, report.CustomersLost));
            body.AppendLine(string.Format(texts.reportTrustFormat, report.StartTrust, state.trust, (state.trust - report.StartTrust).ToString("+0;-0;0")));
            body.AppendLine(string.Format(texts.reportReputationFormat, report.StartReputation, state.reputation, (state.reputation - report.StartReputation).ToString("+0;-0;0")));
            if (report.Charges > 0) body.AppendLine(string.Format(texts.reportChargesFormat, report.Charges));
            if (report.Rent > 0) body.AppendLine(string.Format(texts.reportRentFormat, report.Rent));
            body.AppendLine();

            int net = report.Net(state.money);
            string color = ColorUtility.ToHtmlStringRGB(net >= 0 ? gainColor : lossColor);
            string signed = net > 0 ? "+" + net : net.ToString();
            body.Append($"<color=#{color}>{string.Format(texts.reportNetFormat, signed)}</color>");
            bodyText.text = MoneyText.CleanSignedZeroes(body.ToString());
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}

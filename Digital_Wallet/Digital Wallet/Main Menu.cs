
using System;
using System.Windows.Forms;

namespace Digital_Wallet
{
    public partial class Main_Menu : Form
    {
        public Main_Menu()
        {
            InitializeComponent();
        }
        private void Main_Menu_Load(object sender, EventArgs e)
        {

        }
        private void OpenForm(Form childForm)
        {
            this.Hide();

            childForm.FormClosed += (s, e) =>
            {
                this.Show();
            };

            childForm.Show();
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            OpenForm(new Customer_Management());
        }

        private void btnWallet_Click(object sender, EventArgs e)
        {
            OpenForm(new Wallet_Management_Form());
        }

        private void btnBankAccount_Click(object sender, EventArgs e)
        {
            OpenForm(new Bank_Account_Management());
        }

        private void btnAgent_Click(object sender, EventArgs e)
        {
            OpenForm(new Agent_Management());
        }

        private void btnKYC_Click(object sender, EventArgs e)
        {
            OpenForm(new KYC_Management());
        }

        private void btnMerchant_Click(object sender, EventArgs e)
        {
            OpenForm(new Merchant_Management());
        }

        private void btnTransaction_Click(object sender, EventArgs e)
        {
            OpenForm(new Transaction_Management());
        }

        private void btnMoneyTransfer_Click(object sender, EventArgs e)
        {
            OpenForm(new Money_Transfer());
        }

        private void btnBillPayment_Click(object sender, EventArgs e)
        {
            OpenForm(new Bill_Payment());
        }

        private void btnMobileRecharge_Click(object sender, EventArgs e)
        {
            OpenForm(new Mobile_Recharge());
        }

        private void btnWalletCard_Click(object sender, EventArgs e)
        {
            OpenForm(new Wallet_Card_Management());
        }

        private void btnCustomer_Click_1(object sender, EventArgs e)
        {
            

            OpenForm(new Customer_Management());
        }
    }
}

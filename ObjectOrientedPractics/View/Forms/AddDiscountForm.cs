using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ObjectOrientedPractics.Model.Enums;

namespace ObjectOrientedPractics.View
{
    public partial class AddDiscountForm : Form
    {
        /// <summary>
        /// Выбранная категория для скидки
        /// </summary>
        public Category SelectedCategory { get; private set; }

        public AddDiscountForm()
        {
            InitializeComponent();

            foreach (Category category in Enum.GetValues(typeof(Category)))
            {
                categoryComboBox.Items.Add(category);
            }

            categoryComboBox.SelectedIndex = 0;
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            // Сохраняем выбранную категорию в свойство, чтобы главная вкладка её забрала
            SelectedCategory = (Category)categoryComboBox.SelectedItem;
            this.DialogResult = DialogResult.OK;
        }
    }
}

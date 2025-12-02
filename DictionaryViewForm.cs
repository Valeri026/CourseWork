using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WordChains
{
    public partial class DictionaryViewForm : Form
    {
        public DictionaryViewForm(List<string> dictionary)//конструктор формы словаря
        {
            InitializeComponent();//создает элементы окна

            foreach (var word in dictionary)//добавляем все слова в список
            {
                listBoxWords.Items.Add(word);
            }

            int threeLetterWords = 0;//счет слова по длине
            int fourLetterWords = 0;

            foreach (string word in dictionary)
            {
                if (word.Length == 3) threeLetterWords++;
                if (word.Length == 4) fourLetterWords++;
            }

            labelStats.Text = $"Всего слов: {dictionary.Count} (3 буквы: {threeLetterWords}, 4 буквы: {fourLetterWords})";
            listBoxWords.Sorted = true;//сортировка по алфавиту
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace WordChains
{
    public partial class MainMenuForm : Form
    {
        public List<string> GameDictionary { get; private set; }
        public string SelectedDifficulty { get; private set; } = "Легкий";
        public int SelectedWordLength { get; private set; } = 3;

        private SoundPlayer player;

        public MainMenuForm()//конструктор главной формы, выполняется при запуске программы
        {
            InitializeComponent();//создание кнопок
            comboWordLength.SelectedIndex = 0;//выбор 3 б по умолчанию
            LoadEmbeddedDictionary();//загрузка словаря из файла в память
            PlayBackgroundMusic();//включение музыки
        }

        private void PlayBackgroundMusic()//функция включ музыки
        {
            try
            {
                player = new SoundPlayer();//создание проигрывателя звука
                player.SoundLocation = AppDomain.CurrentDomain.BaseDirectory + "\\Resources\\bax.wav";//находит файл
                player.PlayLooping();//зацикливание музыки
            }
            catch (Exception)
            {

            }
        }

        private void LoadEmbeddedDictionary()//загружает словарь из resources
        {
            GameDictionary = new List<string>();//сохдание пустого списка для слов
            try
            {
                var assembly = Assembly.GetExecutingAssembly();//получ доступа к файлу программы
                var resourceName = "WordChains.dictionary.txt";//имя файла со словами
                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                using (StreamReader reader = new StreamReader(stream))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)//чтение файла построчно
                    {
                        var word = line.Trim().ToUpper();//очистка и переыод в верхний регистр
                        if (!GameDictionary.Contains(word))//проверка наличия слова в списке
                        {
                            GameDictionary.Add(word);//добавл уникального слова
                        }
                    }
                }
                labelDictionaryInfo.Text = $"Словарь: {GameDictionary.Count} слов";
            }
            catch (Exception)
            {
                labelDictionaryInfo.Text = "Словарь: ошибка загрузки";
            }
        }

        private void buttonStart_Click(object sender, EventArgs e)//срабат, когда игрок хочет начать игру
        {
            if (GameDictionary == null || GameDictionary.Count == 0)//проверка наличия словаря
            {
                MessageBox.Show("Словарь не загружен!", "Ошибка");
                return;
            }

            var wordsOfLength = new List<string>();//выбор слова нужной длины
            foreach (string word in GameDictionary)
            {
                if (word.Length == SelectedWordLength)
                {
                    wordsOfLength.Add(word);
                }
            }

            if (wordsOfLength.Count < 2)//достаточность
            {
                MessageBox.Show($"В словаре недостаточно слов из {SelectedWordLength} букв! \nПопробуйте другую длину слова.", "Ошибка");
                return;
            }

            this.Hide();//прячет главное меню
            GameForm gameForm = new GameForm(GameDictionary, SelectedDifficulty, SelectedWordLength);//создание игрового окна и передака ему настроек
            gameForm.ShowDialog();//показ игрового окна
            this.Show();//показ меню после игры
        }

        private void buttonRules_Click(object sender, EventArgs e)
        {
            RulesForm rulesForm = new RulesForm();//создание окна правил
            rulesForm.ShowDialog();//показ
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            player?.Stop();
            Application.Exit();//закрытие программы
        }

        private void labelDictionaryInfo_Click(object sender, EventArgs e)//открытие окна со словарем
        {
            if (GameDictionary == null || GameDictionary.Count == 0)
            {
                MessageBox.Show("Словарь не загружен!", "Информация");
                return;
            }
            DictionaryViewForm dictView = new DictionaryViewForm(GameDictionary);//создание окна и передача слов
            dictView.ShowDialog();//показ
        }

        private void comboWordLength_SelectedIndexChanged(object sender, EventArgs e)//сохранение выбранной длины слов
        {
            if (comboWordLength.SelectedItem != null) SelectedWordLength = int.Parse(comboWordLength.SelectedItem.ToString());
        }
        //сохранение выбранной сложности
        private void radioEasy_CheckedChanged(object sender, EventArgs e)
        {
            if (radioEasy.Checked) SelectedDifficulty = "Легкий";
        }

        private void radioMadium_CheckedChanged(object sender, EventArgs e)
        {
            if (radioMadium.Checked) SelectedDifficulty = "Сложный";
        }

        private void radioHard_CheckedChanged(object sender, EventArgs e)
        {
            if (radioHard.Checked) SelectedDifficulty = "Сложный";
        }
    }
}

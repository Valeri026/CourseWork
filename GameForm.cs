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
    public partial class GameForm : Form //основная игровая форма, которая реализует всю логику игры
    {
        private List<string> gameDictionary; //копии словаря для текущей игры, быстрый доступ в нов игре
        private string startWord; //начальное слово
        private string endWord;//уелевое слово
        private string currentWord;//текущее слово
        private int maxSteps;
        private int currentStep;//текущий номер хода
        private List<string> wordChain;//использованные слова
        private Random random;
        private string currentDifficulty;//текущ ур сложности
        private int currentWordLength;//длина слов в текущей игре

        public GameForm(List<string> dict, string difficulty, int wordLength)//конструктах, в параметры передаются настройки из главного меню
        {
            InitializeComponent();//инициализация элементов интерфейса
            gameDictionary = dict;//сохранение переданного словаря в поле класса
            random = new Random();
            currentDifficulty = difficulty;//сохраниение уровня сложности
            currentWordLength = wordLength;//сохранение длины слов
            InitializeGame();//начало новой игры
            UpdateInterface();//обновление интерфейса

        }

        private void InitializeGame()//иниц нов игры
        {
            var wordsOfLength = new List<string>();//создаем временный список для слов тек длины
            foreach (string word in gameDictionary)//фильтруем слова по выбранной длине
            {
                if (word.Length == currentWordLength)//проверяем совпадения
                {
                    wordsOfLength.Add(word);
                }
            }

            startWord = wordsOfLength[random.Next(wordsOfLength.Count)];//случайно выбираем начальное слово
            do
            {
                endWord = wordsOfLength[random.Next(wordsOfLength.Count)];
            }
            while (startWord == endWord);

            switch (currentDifficulty)//лимит ходов
            {
                case "Легкий": maxSteps = 16; break;
                case "Средний": maxSteps = 10; break;
                case "Сложный": maxSteps = 6; break;
                default: maxSteps = 10; break;
            }

            currentStep = 0; //сбрасываем состояние игры
            currentWord = startWord;
            wordChain = new List<string> { startWord };

            labelTarget.Text = $"{startWord} → {endWord}";//обновляем интерфейс
            labelSteps.Text = $"{currentStep}/{maxSteps}";

            listBoxChain.Items.Clear();//очищаем  textbox
            listBoxChain.Items.Add($"{startWord}");//добавл нач слово
            buttonMakeStep.Enabled = true;//активируем кнопку хода
        }


        private void UpdateInterface()//обновление интерфейса
        {
            if (labelCurrentWord.Text != currentWord)//обновление текущего слова
            {
                labelCurrentWord.Text = currentWord;
            }

            labelSteps.Text = $"Шагов: {currentStep}/{maxSteps}";//лбновление счетчика ходов

            if (currentWord == endWord)//проверка победы
            {
                MessageBox.Show($"Поздравляем! Вы достигли цели за {currentStep} шагов!", "Победа!");
                buttonMakeStep.Enabled = false;
            }
            else if (currentStep >= maxSteps)//проверка проигрыша
            {
                MessageBox.Show($"Вы исчерпали все {maxSteps} попыток!", "Игра окончена");
                buttonMakeStep.Enabled = false;
            }
        }

        private bool IsOneLetterDifference(string word1, string word2)//проверка разницы в одну букву
        {
            if (word1.Length != word2.Length) 
                return false;//возвращает false, если длины разные

            int differences = 0;//счетчик различий
            for (int i = 0; i < word1.Length; i++)//перебирает буквы слов
            {
                if (word1[i] != word2[i]) 
                    differences++;//увеличивает счетчик если буквы разные
                if (differences > 1) 
                    return false;//возвращает false если больше одной разницы
            }
            return differences == 1;//возвращает true если ровно одна разница
        }

        private void buttonMakeStep_Click(object sender, EventArgs e)//обработчик события кнопки сделать ход
        {
            string newWord = textBoxNewWord.Text.Trim().ToUpper();//удаляем пробелы и записывает в верхнем регистре введенные слова

            if (string.IsNullOrEmpty(newWord))//провер пустой ввод
            {
                MessageBox.Show("Введите слово!", "Ошибка");
                return;
            }

            if (!IsValidMove(newWord)) return;//провер правильность хода

            currentStep++;//обноаляем состояние игры
            currentWord = newWord;//меняем текущее слово
            wordChain.Add(newWord);
            listBoxChain.Items.Add($"{newWord}");//обн интерфейса
            textBoxNewWord.Text = "";//очищаем поле ввода для след хода
            textBoxNewWord.Focus();//устанавл фокус на ввод
            labelCurrentWord.Text = currentWord;//обновляем текущее слово прямо
            UpdateInterface();
        }

        private bool IsValidMove(string newWord)//проверка правильности хода
        {
            if (newWord.Length != currentWord.Length)//проверяет длину слова
            {
                MessageBox.Show("Слово должно быть такой же длины!", "Ошибка"); 
                return false; // Возвращает false
            }

            if (!IsOneLetterDifference(currentWord, newWord))//проверяет разницу в одну букву
            {
                MessageBox.Show("Можно изменить только одну букву!", "Ошибка");
                return false; 
            }

            if (!gameDictionary.Contains(newWord))//проверяет наличие слова в словаре
            {
                MessageBox.Show("Слова нет в словаре!", "Ошибка"); 
                return false; 
            }

            if (wordChain.Contains(newWord))//проверяет было ли слово уже использовано
            {
                MessageBox.Show("Это слово уже было в цепочке!", "Ошибка"); 
                return false; 
            }

            return true; // Возвращает true если все проверки пройдены
        }

        private int hintIndex = 0;//для циклического перебора подсказок

        private void buttonHint_Click(object sender, EventArgs e)//обр событ для подсказки
        {
            var availableWords = new List<string>();//ищем всевозможные ходы

            foreach (string word in gameDictionary)
            {
                if (word.Length == currentWord.Length && IsOneLetterDifference(currentWord, word) && !wordChain.Contains(word))
                {
                    availableWords.Add(word);
                }
            }

            if (availableWords.Count > 0)//обрабатываем найденные слова
            {
                textBoxNewWord.Text = availableWords[hintIndex % availableWords.Count];//используем остаток от деления, для цикличности
                textBoxNewWord.Focus();
                hintIndex++;//увеличиваем индекс для следующей подсказки
                
                if (hintIndex >= availableWords.Count)//если дошли до конца списка - начинаем сначала
                {
                    hintIndex = 0;
                }
            }
            else
            {
                MessageBox.Show("Нет доступных ходов!", "Подсказка");
            }
        }

        private void buttonRestart_Click(object sender, EventArgs e)
        {
            textBoxNewWord.Text = "";//поля ввода очищается
            InitializeGame();//начало новой игры
            UpdateInterface();//обновление экрана
        }

        private void buttonMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void listBoxChain_SelectedIndexChanged(object sender, EventArgs e)//окгда выбирают слово из истории
        {
            if (listBoxChain.SelectedItem != null)//проверяет выбран ли элемент
            {
                textBoxNewWord.Text = listBoxChain.SelectedItem.ToString();//вставляет выбранное слово
                textBoxNewWord.Focus();//устанавливает фокус на поле ввода
            }
        }
    }
}


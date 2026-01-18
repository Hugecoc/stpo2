using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace стпо2
{
    public partial class Form1 : Form
    {

        private List<TestCase> testCases = new List<TestCase>();
        public Form1()
        {
            InitializeComponent();

            // Для кликабельных ссылок
            richTextBoxResult.DetectUrls = true;
            richTextBoxResult.ReadOnly = true;
            richTextBoxResult.LinkClicked += RichTextBoxResult_LinkClicked;
        }

        private void RichTextBoxResult_LinkClicked(object sender, LinkClickedEventArgs e)
        {
            Process.Start(e.LinkText);
        }


        private List<SearchResult> ExecuteSearch(string url, string pattern)
        {
            List<SearchResult> results = new List<SearchResult>();

            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(pattern))
                return results;

            string html;

            try
            {
                ChromeOptions options = new ChromeOptions();
                options.AddArgument("--headless");
                options.AddArgument("--disable-gpu");
                options.AddArgument("--no-sandbox");

                using (IWebDriver driver = new ChromeDriver(options))
                {
                    driver.Navigate().GoToUrl(url);
                    html = driver.PageSource;
                }
            }
            catch
            {
                return results;
            }

            Regex regex;
            try
            {
                regex = new Regex(pattern, RegexOptions.IgnoreCase);
            }
            catch
            {
                return results;
            }

            string[] htmlLines = html.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            int htmlCursor = 0;

            for (int lineIndex = 0; lineIndex < htmlLines.Length; lineIndex++)
            {
                string htmlLine = htmlLines[lineIndex];
                int lineStartPosition = htmlCursor;
                htmlCursor += htmlLine.Length + 1;

                string textLine = Regex.Replace(htmlLine, "<.*?>", " ");

                MatchCollection matches = regex.Matches(textLine);
                HashSet<string> foundWordsInLine =
                    new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (Match match in matches)
                {
                    string fullWord =
                        ExtractWholeWord(textLine, match.Index, match.Length);

                    if (string.IsNullOrWhiteSpace(fullWord))
                        continue;

                    if (foundWordsInLine.Contains(fullWord))
                        continue;

                    foundWordsInLine.Add(fullWord);

                    string context = BuildContext(textLine, fullWord);
                    int lineNumber = CountLines(html, lineStartPosition);

                    results.Add(new SearchResult
                    {
                        Url = url,
                        Match = fullWord,
                        Context = context,
                        LineNumber = lineNumber
                    });
                }
            }

            return results;
        }
        private void buttonSearch_Click(object sender, EventArgs e)
        {
            richTextBoxResult.Clear();

            var results = ExecuteSearch(
                textBoxUrl.Text.Trim(),
                textBoxRegex.Text.Trim()
            );

            if (results.Count == 0)
            {
                richTextBoxResult.Text = "Совпадений не найдено.";
                return;
            }

            foreach (var r in results)
            {
                richTextBoxResult.AppendText(
                    $"Страница: {r.Url}\n" +
                    $"Совпадение: {r.Match}\n" +
                    $"Номер строки: {r.LineNumber}\n" +
                    $"Контекст: {r.Context}\n\n"
                );
            }
        }
        private void buttonRunTests_Click(object sender, EventArgs e)
        {
            flowLayoutPanelTests.Controls.Clear();
            dataGridViewTests.Rows.Clear();
            richTextBoxResult.Clear(); // пункт 5.B

            openFileDialogTests.Filter = "Text files (*.txt)|*.txt";
            if (openFileDialogTests.ShowDialog() != DialogResult.OK)
                return;

            testCases = LoadTestCases(openFileDialogTests.FileName);

            foreach (var test in testCases)
            {
                // ИСПОЛЬЗУЕТСЯ ТВОЯ СУЩЕСТВУЮЩАЯ ЛОГИКА
                test.Results = ExecuteSearch(test.Url, test.Pattern);
                CreateTestButton(test);
            }
        }
        private List<TestCase> LoadTestCases(string path)
        {
            var list = new List<TestCase>();
            var lines = System.IO.File.ReadAllLines(path);

            for (int i = 0; i < lines.Length;)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    i++;
                    continue;
                }

                var test = new TestCase
                {
                    Name = lines[i++].Trim(),
                    Url = lines[i++].Trim(),
                    Pattern = lines[i++].Trim()
                };

                list.Add(test);
            }
            return list;
        }
        private void CreateTestButton(TestCase test)
        {
            Button btn = new Button();
            btn.Text = test.Name;
            btn.Width = 150;
            btn.Height = 30;

            btn.Click += (s, e) =>
            {
                ShowTestResults(test);
            };

            flowLayoutPanelTests.Controls.Add(btn);
        }
        private void ShowTestResults(TestCase test)
        {
            dataGridViewTests.Rows.Clear();

            int index = 1;

            foreach (var r in test.Results)
            {
                dataGridViewTests.Rows.Add(
                    index,
                    r.Match,
                    r.Context,
                    r.LineNumber
                );

                index++;
            }
        }

        // ===== Подсчёт строк по \n до позиции =====
        private int CountLines(string text, int position)
        {
            int lines = 1;
            for (int i = 0; i < position && i < text.Length; i++)
            {
                if (text[i] == '\n')
                    lines++;
            }
            return lines;
        }

        // === Получаем целое слово (границы — не буква и не цифра) ===
        private string ExtractWholeWord(string line, int index, int length)
        {
            int start = index;
            int end = index + length;

            while (start > 0 && char.IsLetterOrDigit(line[start - 1]))
                start--;

            while (end < line.Length && char.IsLetterOrDigit(line[end]))
                end++;

            return line.Substring(start, end - start);
        }

        // === Формирование контекста по правилу одного пробела ===
        private string BuildContext(string line, string matchWord)
        {
            // Разбиваем по двум пробелам (границы HTML-узлов)
            string[] segments = Regex.Split(line, @"\s{2,}");

            foreach (string segment in segments)
            {
                if (segment.Contains(matchWord))
                {
                    // Внутри сегмента слова разделены одним пробелом
                    string[] words = segment.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    for (int i = 0; i < words.Length; i++)
                    {
                        if (words[i] == matchWord)
                        {
                            string left = (i > 0) ? words[i - 1] : null;
                            string right = (i < words.Length - 1) ? words[i + 1] : null;

                            if (left == null && right == null)
                                return matchWord;

                            if (left != null && right != null)
                                return $"{left} {matchWord} {right}";

                            if (left != null)
                                return $"{left} {matchWord}";

                            return $"{matchWord} {right}";
                        }
                    }
                }
            }

            return matchWord;
        }

        private void richTextBoxResult_LinkClicked(object sender, LinkClickedEventArgs e)
        {

            Process.Start(e.LinkText);

        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(richTextBoxResult.Text))
            {
                MessageBox.Show("Нет данных для сохранения.", "Сохранение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Текстовый файл (*.txt)|*.txt";
                saveDialog.Title = "Сохранить результат";
                saveDialog.FileName = "result.txt";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        System.IO.File.WriteAllText(
                            saveDialog.FileName,
                            richTextBoxResult.Text,
                            System.Text.Encoding.UTF8
                        );

                        MessageBox.Show("Файл успешно сохранён.",
                            "Сохранение",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при сохранении файла:\n" + ex.Message,
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void buttonSaveTests_Click(object sender, EventArgs e)
        {
            if (dataGridViewTests.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для сохранения.", "Сохранение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV файл (*.csv)|*.csv|Текстовый файл (*.txt)|*.txt";
                dialog.FileName = "test_results";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    SaveDataGridViewToFile(dialog.FileName);
                    MessageBox.Show("Результаты тест-кейсов сохранены.",
                        "Готово",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения:\n" + ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void SaveDataGridViewToFile(string path)
        {
            var sb = new System.Text.StringBuilder();

            // Заголовки
            for (int i = 0; i < dataGridViewTests.Columns.Count; i++)
            {
                sb.Append(dataGridViewTests.Columns[i].HeaderText);
                if (i < dataGridViewTests.Columns.Count - 1)
                    sb.Append(";");
            }
            sb.AppendLine();

            // Строки
            foreach (DataGridViewRow row in dataGridViewTests.Rows)
            {
                if (row.IsNewRow)
                    continue;

                for (int i = 0; i < row.Cells.Count; i++)
                {
                    sb.Append(row.Cells[i].Value?.ToString());
                    if (i < row.Cells.Count - 1)
                        sb.Append(";");
                }
                sb.AppendLine();
            }

            System.IO.File.WriteAllText(path, sb.ToString(), System.Text.Encoding.UTF8);
        }


    }

    class TestCase
    {
        public string Name;
        public string Url;
        public string Pattern;
        public List<SearchResult> Results = new List<SearchResult>();
    }

    public class SearchResult
    {
        public string Url { get; set; }
        public string Match { get; set; }
        public string Context { get; set; }
        public int LineNumber { get; set; }

    }
}

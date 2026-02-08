using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using Microsoft.Win32;
using System.Xml.Serialization;

namespace WpfApp8
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Note> Notes { get; set; } = new ObservableCollection<Note>();
        private Note selectedNote;

        public MainWindow()
        {
            InitializeComponent();
            NotesListBox.ItemsSource = Notes;
        }

        private void NotesListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            selectedNote = NotesListBox.SelectedItem as Note;
            if (selectedNote != null)
            {
                TitleTextBox.Text = selectedNote.Title;
                ContentTextBox.Text = selectedNote.Content;
            }
        }

        private void AddNote_Click(object sender, RoutedEventArgs e)
        {
            string title = TitleTextBox.Text.Trim();
            string content = ContentTextBox.Text.Trim();

            if (string.IsNullOrEmpty(title) && string.IsNullOrEmpty(content))
            {
                MessageBox.Show("Заполните заголовок или содержимое","Ошибка", MessageBoxButton.OK);
                return;
            }

            var note = new Note
            {
                Title = title,
                Content = content
            };

            Notes.Add(note);
            NotesListBox.SelectedItem = note;

            TitleTextBox.Clear();
            ContentTextBox.Clear();
        }


        private void SaveNotes_Click(object sender, RoutedEventArgs e)
        {
            UpdateSelectedNote();

            var nonEmptyNotes = new ObservableCollection<Note>();
            foreach (var note in Notes)
            {
                if (!string.IsNullOrWhiteSpace(note.Title) || !string.IsNullOrWhiteSpace(note.Content))
                    nonEmptyNotes.Add(note);
            }

            if (nonEmptyNotes.Count == 0)
            {
                MessageBox.Show("Нет заметок для сохранения", "Внимание", MessageBoxButton.OK);
                return;
            }

            var dlg = new Microsoft.Win32.SaveFileDialog();
            dlg.Filter = "JSON Files (*.json)|*.json|XML Files (*.xml)|*.xml";
            if (dlg.ShowDialog() == true)
            {
                string path = dlg.FileName;
                if (System.IO.Path.GetExtension(path).ToLower() == ".json")
                {
                    var json = System.Text.Json.JsonSerializer.Serialize(nonEmptyNotes);
                    System.IO.File.WriteAllText(path, json);
                }
                else if (System.IO.Path.GetExtension(path).ToLower() == ".xml")
                {
                    var serializer = new System.Xml.Serialization.XmlSerializer(typeof(ObservableCollection<Note>));
                    using (var stream = System.IO.File.Create(path))
                    {
                        serializer.Serialize(stream, nonEmptyNotes);
                    }
                }
            }
        }


        private void LoadNotes_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog();
            dlg.Filter = "JSON Files (*.json)|*.json|XML Files (*.xml)|*.xml";
            if (dlg.ShowDialog() == true)
            {
                string path = dlg.FileName;
                if (Path.GetExtension(path).ToLower() == ".json")
                {
                    var file = File.ReadAllText(path);
                    Notes = JsonSerializer.Deserialize<ObservableCollection<Note>>(file);
                }
                else if (Path.GetExtension(path).ToLower() == ".xml")
                {
                    var serializer = new XmlSerializer(typeof(ObservableCollection<Note>));
                    using (var stream = File.OpenRead(path))
                    {
                        Notes = (ObservableCollection<Note>)serializer.Deserialize(stream);
                    }
                }
                NotesListBox.ItemsSource = Notes;
            }
        }

        private void UpdateSelectedNote()
        {
            if (selectedNote != null)
            {
                selectedNote.Title = TitleTextBox.Text;
                selectedNote.Content = ContentTextBox.Text;
                NotesListBox.Items.Refresh();
            }
        }
        private void TitleTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdateSelectedNote();
        }

        private void ContentTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdateSelectedNote();
        }
    }

    public class Note
    {
        public string Title { get; set; }
        public string Content { get; set; }
    }
}

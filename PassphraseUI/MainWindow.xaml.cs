using System.Windows;
using System.Windows.Controls;
using PassphraseCore;

namespace PassphraseUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CopyButton_Click(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(PassphraseTextBox.Text);
        }

        private void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            Passphrase.Length length = Enum.Parse<Passphrase.Length>(
                (string)((ComboBoxItem)LengthComboBox.SelectedItem).Tag);
            
            Passphrase.JoinCharacter joinCharacter = Enum.Parse<Passphrase.JoinCharacter>(
                (string)((ComboBoxItem)JoinCharacterComboBox.SelectedItem).Tag);

            string passphrase = Passphrase.Generate(length, joinCharacter);
            PassphraseTextBox.Text = passphrase;
            CopyButton.IsEnabled = true;
        }
    }
}
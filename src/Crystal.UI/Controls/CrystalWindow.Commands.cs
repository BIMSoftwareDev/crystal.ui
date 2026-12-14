using System.Windows;
using System.Windows.Input;

namespace Crystal.UI.Controls
{
    public partial class CrystalWindow
    {
        private static DependencyProperty RegisterCommand(string name)
            => DependencyProperty.Register(name, typeof(ICommand), typeof(CrystalWindow), new PropertyMetadata(null));

        public static readonly DependencyProperty HelpCommandProperty = RegisterCommand(nameof(HelpCommand));
        public static readonly DependencyProperty InstructionCommandProperty = RegisterCommand(nameof(InstructionCommand));
        public static readonly DependencyProperty VideoCommandProperty = RegisterCommand(nameof(VideoCommand));
        public static readonly DependencyProperty SettingsCommandProperty = RegisterCommand(nameof(SettingsCommand));

        public ICommand? HelpCommand { get => (ICommand?)GetValue(HelpCommandProperty); set => SetValue(HelpCommandProperty, value); }
        public ICommand? InstructionCommand { get => (ICommand?)GetValue(InstructionCommandProperty); set => SetValue(InstructionCommandProperty, value); }
        public ICommand? VideoCommand { get => (ICommand?)GetValue(VideoCommandProperty); set => SetValue(VideoCommandProperty, value); }
        public ICommand? SettingsCommand { get => (ICommand?)GetValue(SettingsCommandProperty); set => SetValue(SettingsCommandProperty, value); }
    }
}
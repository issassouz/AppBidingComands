using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace AppBindingCommands.ViewModels
{
    public class UsuarioViewModel : INotifyPropertyChanged
    {
        public UsuarioViewModel() 
        {
            ShowMessageCommand = new Command(ShowMessage);
            CountCommand = new Command(async () => await CountCharacters());
        }

        public event PropertyChangedEventHandler? PropertyChanged;


        void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string name = string.Empty;



        //propriedade
        public string Name
        {
            get => name;
            set
            {
                name = value;
                OnPropertyChanged(nameof(Name));
                OnPropertyChanged(nameof(DisplayMessage));
            }
        }

        public string displayName => $"Nome digitado: {Name}";

        private string displayMessage = string.Empty;
        public string DisplayMessage
        {
            get => displayMessage;
            set
            {
                if (displayMessage == value)
                    return;
                displayMessage = value;
                OnPropertyChanged(nameof(DisplayMessage));
            }
        }
        
    
    public ICommand ShowMessageCommand { get; }
        public Command CounterCommand { get; }

        public void ShowMessage ()
        {
           DateTime data = DateTime.Now;
           DisplayMessage = $"Boa noite {Name} , Hoje é {data}";
        }

        public async Task CountCharacters()
        {
            string nameLenght = string.Format("Seu nome tem {0} Letras ", name.Length);

            await Application.Current.MainPage.DisplayAlert("Informação ", nameLenght, "Ok");

        }
        public ICommand CountCommand {  get; }



     }
}

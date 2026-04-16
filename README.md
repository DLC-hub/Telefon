модель Contact с полями Name (имя контакта) и Phone (номер телефона).
<img width="894" height="478" alt="image" src="https://github.com/user-attachments/assets/caaa0467-fba2-4b8a-9ea5-e84334f39a29" />

iewModel (MainViewModel) с командами добавления и удаления контактов (AddCommand, DeleteCommand) Команда AddCommand – без параметра, DeleteCommand – с параметром.
<img width="526" height="144" alt="image" src="https://github.com/user-attachments/assets/eabe174d-48dd-4348-931f-26670a7b84ba" />


Использовать ObservableCollection для хранения списка контактов с автоматическим обновлением UI.
![Uploading image.png…]()

public MainViewModel()
{
    Contacts = new ObservableCollection<Contact>();
    AddCommand = new RelayCommand(AddContact);
    DeleteCommand = new RelayCommand(DeleteContact, CanDelete);
}


Реализация валидации данных: имя контакта не должно быть пустым, номер телефона должен соответствовать формату (например, +7XXXXXXXXXX или без кода страны).
![Uploading image.png…]()
  private void AddContact(object parameter = null)
  
  {
      var newContact = new Contact
      {
          Name = "Новый контакт",
          Phone = "+79991234567"
      };
      Contacts.Add(newContact);
  }



Отображать список контактов в элементе DataGrid или ListView с возможностью выбора контакта для удаления.
![Uploading image.png…]()
![Uploading image.png…]()

 private void AddContact(object parameter = null)
 {
     var newContact = new Contact
     {
         Name = "Новый контакт",
         Phone = "+79991234567"
     };
     Contacts.Add(newContact);
 }

 private void DeleteContact(object parameter)
 {
     if (parameter is Contact contact)
         Contacts.Remove(contact);
 }

 private bool CanDelete(object parameter)
 {
     return parameter is Contact contact && contact != null;
 }
 

Обеспечить привязку данных (Data Binding) между XAML-разметкой и свойствами ViewModel.
![Uploading image.png…]()

<DataGrid Grid.Row="1" ItemsSource="{Binding Contacts}"
          SelectedItem="{Binding SelectedContact}"
          AutoGenerateColumns="False" Margin="0,0,0,10">
    <DataGrid.Columns>
        <DataGridTextColumn Header="Имя" Binding="{Binding Name}" Width="*"/>
        <DataGridTextColumn Header="Телефон" Binding="{Binding Phone}" Width="150"/>
    </DataGrid.Columns>
</DataGrid>

Contact:
INotifyPropertyChanged — позволяет уведомлять интерфейс об изменении свойств.
OnPropertyChanged — метод, вызывающий событие изменения свойства.

RelayCommand.cs:
RelayCommand — универсальная команда для привязки кнопок к логике.

CanExecute — определяет, может ли команда быть выполнена.

Execute — выполняет действие команды.

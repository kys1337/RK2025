using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using _102_Tihonov_4.Entity;

namespace _102_Tihonov_4.ViewModels
{
    public class MainWindowViewModel : BaseViewModel
    {
        private readonly Entities _context;  // ← ИЗМЕНЕНО: Entities вместо AisEntities

        private ObservableCollection<Group> _groups;
        public ObservableCollection<Group> Groups
        {
            get => _groups;
            set
            {
                _groups = value;
                OnPropertyChanged();
            }
        }

        private string _searchText = "";
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
            }
        }

        private string _selectedSort;
        public string SelectedSort
        {
            get => _selectedSort;
            set
            {
                _selectedSort = value;
                OnPropertyChanged();
            }
        }

        public ICommand SearchCommand { get; }

        public MainWindowViewModel()
        {
            _context = new Entities();  // ← ИЗМЕНЕНО: Entities вместо AisEntities
            Groups = new ObservableCollection<Group>();
            SelectedSort = "По возрастанию названия группы";
            SearchCommand = new RelayCommand(_ => ExecuteSearch());

            // Загружаем все данные при запуске
            ExecuteSearch();
        }

        private void ExecuteSearch()
        {
            try
            {
                // Запрос к таблице Group
                var query = _context.Group.AsQueryable();  // ← Здесь Groups должно работать

                // Поиск по названию группы (Вариант 4)
                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    query = query.Where(g => g.Title.Contains(SearchText));
                }

                // Сортировка (Вариант 4)
                if (SelectedSort == "По возрастанию названия группы")
                {
                    query = query.OrderBy(g => g.Title);
                }
                else if (SelectedSort == "По убыванию названия группы")
                {
                    query = query.OrderByDescending(g => g.Title);
                }

                // Выполняем запрос
                var resultList = query.ToList();

                // Обновляем DataGrid
                Groups.Clear();
                foreach (var item in resultList)
                {
                    Groups.Add(item);
                }

                // Сообщение об отсутствии результатов
                if (Groups.Count == 0)
                {
                    MessageBox.Show("Результаты поиска отсутствуют.", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                // Обработка ошибок
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
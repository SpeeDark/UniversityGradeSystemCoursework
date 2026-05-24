// ConsoleUI.cs
using Coursework.Database;
using Coursework.Logging;

namespace Coursework
{
    public class ConsoleUI
    {
        private readonly DbController _db;
        private readonly BinaryChangeLogger? _logger;
        private bool _running = true;

        public ConsoleUI(DbController db, BinaryChangeLogger? logger = null)
        {
            _db = db;
            _logger = logger;
        }

        public void Run()
        {
            while (_running)
            {
                WriteLineInColor("\nГЛАВНОЕ МЕНЮ", ConsoleColor.Yellow);
                Console.WriteLine("1. Управление группами");
                Console.WriteLine("2. Управление студентами");
                Console.WriteLine("3. Управление предметами");
                Console.WriteLine("4. Управление оценками");
                Console.WriteLine("5. Просмотр бинарного лога изменений");
                Console.WriteLine("0. Выход");
                Console.Write("\nВыберите пункт: ");

                var choice = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ManageGroups(); break;
                    case "2": ManageStudents(); break;
                    case "3": ManageSubjects(); break;
                    case "4": ManageGrades(); break;
                    case "5": ShowBinaryLog(); break;
                    case "0": _running = false; break;
                    default: ShowError("Неверный выбор. Попробуйте снова."); break;
                }
            }
            Console.ResetColor();
        }

        #region GroupManagement
        private void ManageGroups()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                WriteLineInColor("УПРАВЛЕНИЕ ГРУППАМИ", ConsoleColor.Yellow);
                Console.WriteLine("1. Показать все группы");
                Console.WriteLine("2. Добавить группу");
                Console.WriteLine("3. Редактировать группу");
                Console.WriteLine("4. Удалить группу");
                Console.WriteLine("5. Показать группы по курсу");
                Console.WriteLine("0. Назад");
                Console.Write("\nВыберите пункт: ");

                var choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1": ShowAllGroups(); break;
                    case "2": AddGroup(); break;
                    case "3": EditGroup(); break;
                    case "4": DeleteGroup(); break;
                    case "5": ShowGroupsByCourse(); break;
                    case "0": back = true; break;
                    default: ShowError("Неверный выбор."); break;
                }

                if (choice != "0")
                {
                    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                }
            }
        }

        private void ShowAllGroups()
        {
            var groups = _db.GetAllGroups();
            if (!groups.Any())
            {
                ShowInfo("Список групп пуст.");
                return;
            }

            WriteLineInColor("\nСПИСОК ГРУПП", ConsoleColor.Green);
            Console.WriteLine($"{"ID",-5} {"Курс",-6} {"Обозначение",-15} {"Студентов",-10}");
            
            foreach (var group in groups)
                Console.WriteLine($"{group.Id,-5} {group.CourseNumber,-6} {group.GroupDesignation,-15} {group.Students.Count,-10}");
        }

        private void AddGroup()
        {
            Console.Write("Введите номер курса (1-4): ");
            if (!int.TryParse(Console.ReadLine(), out int course) || course < 1 || course > 4)
            {
                ShowError("Некорректный номер курса.");
                return;
            }

            Console.Write("Введите обозначение группы (например 101): ");
            string? designation = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(designation))
            {
                ShowError("Обозначение группы не может быть пустым.");
                return;
            }

            try
            {
                var group = _db.CreateGroup(course, designation);
                _logger?.LogChange(ChangeType.Insert, ModelType.Group, group.Id);
                ShowSuccess($"Группа добавлена (ID: {group.Id})");
            }
            catch (Exception ex) { ShowError($"Ошибка при добавлении группы: {ex.Message}"); }
        }

        private void EditGroup()
        {
            ShowAllGroups();
            Console.Write("\nВведите ID группы для редактирования: ");
            if (!int.TryParse(Console.ReadLine(), out int groupId))
            {
                ShowError("Некорректный ID.");
                return;
            }

            var group = _db.GetGroupById(groupId);
            if (group == null)
            {
                ShowError("Группа не найдена.");
                return;
            }

            int newCourse = group.CourseNumber;
            Console.Write($"Новый номер курса (1-4) (текущий: {group.CourseNumber}): ");
            int.TryParse(Console.ReadLine(), out newCourse);
            if (newCourse < 1 || newCourse > 4) newCourse = group.CourseNumber;

            Console.Write($"Новое обозначение (текущее: {group.GroupDesignation}): ");
            string? newDesignation = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(newDesignation))
                newDesignation = group.GroupDesignation;

            try
            {
                if (_db.UpdateGroup(groupId, newCourse, newDesignation))
                {
                    _logger?.LogChange(ChangeType.Update, ModelType.Group, groupId);
                    ShowSuccess("Группа обновлена.");
                }
                else
                    ShowError("Не удалось обновить группу.");
            }
            catch (Exception ex) { ShowError($"Ошибка: {ex.Message}"); }
        }

        private void DeleteGroup()
        {
            ShowAllGroups();
            Console.Write("\nВведите ID группы для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int groupId))
            {
                ShowError("Некорректный ID.");
                return;
            }

            var group = _db.GetGroupById(groupId);
            if (group == null)
            {
                ShowError("Группа не найдена.");
                return;
            }

            if (group.Students.Any())
                WriteLineInColor($"В группе {group.Students.Count} студентов. Удаление группы удалит всех студентов и их оценки.", ConsoleColor.Red);
            if (ConfirmAction("Вы уверены?") == false) return;

            try
            {
                if (_db.DeleteGroup(groupId))
                {
                    _logger?.LogChange(ChangeType.Delete, ModelType.Group, groupId);
                    ShowSuccess("Группа удалена.");
                }
                else
                    ShowError("Не удалось удалить группу.");
            }
            catch (Exception ex) { ShowError($"Ошибка: {ex.Message}"); }
        }

        private void ShowGroupsByCourse()
        {
            Console.Write("Введите номер курса (1-4): ");
            if (!int.TryParse(Console.ReadLine(), out int course) || course < 1 || course > 4)
            {
                ShowError("Некорректный курс.");
                return;
            }

            var groups = _db.GetGroupsByCourse(course);
            if (!groups.Any())
            {
                ShowInfo($"Нет групп на {course} курсе.");
                return;
            }

            WriteLineInColor($"\nГРУППЫ {course} КУРСА", ConsoleColor.Green);
            Console.WriteLine($"{"ID",-5} {"Обозначение",-15} {"Студентов",-10}");

            foreach (var group in groups)
                Console.WriteLine($"{group.Id,-5} {group.GroupDesignation,-15} {group.Students.Count,-10}");
        }
        #endregion

        #region StudentManagement
        private void ManageStudents()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                WriteLineInColor("УПРАВЛЕНИЕ СТУДЕНТАМИ", ConsoleColor.Yellow);
                Console.WriteLine("1. Показать всех студентов");
                Console.WriteLine("2. Показать студентов группы");
                Console.WriteLine("3. Добавить студента");
                Console.WriteLine("4. Редактировать студента");
                Console.WriteLine("5. Удалить студента");
                Console.WriteLine("6. Показать информацию о студенте (с оценками)");
                Console.WriteLine("0. Назад");
                Console.Write("\nВыберите пункт: ");

                var choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1": ShowAllStudents(); break;
                    case "2": ShowStudentsByGroup(); break;
                    case "3": AddStudent(); break;
                    case "4": EditStudent(); break;
                    case "5": DeleteStudent(); break;
                    case "6": ShowStudentInfo(); break;
                    case "0": back = true; break;
                    default: ShowError("Неверный выбор."); break;
                }

                if (choice != "0")
                {
                    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                }
            }
        }

        private void ShowAllStudents()
        {
            var students = _db.GetAllStudents();
            if (!students.Any())
            {
                ShowInfo("Список студентов пуст.");
                return;
            }

            WriteLineInColor("\nВСЕ СТУДЕНТЫ", ConsoleColor.Green);
            Console.WriteLine($"{"ID",-5} {"ФИО",-35} {"Курс",-5} {"Группа",-10}");
            
            foreach (var student in students)
                Console.WriteLine($"{student.Id,-5} {student.FullName(),-35} {student.Group?.CourseNumber,-5} {student.Group?.GroupDesignation,-10}");
        }

        private void ShowStudentsShortInfo()
        {
            var students = _db.GetStudentsShortInfo();
            if (!students.Any())
            {
                ShowError("Нет студентов.");
                return;
            }

            Console.WriteLine("Студенты:");
            Console.WriteLine($"{"ID",-5} {"ФИО",-35}");

            foreach (var s in students)
                Console.WriteLine($"{s.Id,-5} {s.DisplayName,-35}");
        }

        private void ShowStudentsByGroup()
        {
            var groups = _db.GetGroupsShortInfo();
            if (!groups.Any())
            {
                ShowInfo("Нет групп для отображения.");
                return;
            }

            Console.WriteLine("\nВыберите группу:");
            Console.WriteLine($"{"ID",-5} {"Курс",-5} {"Группа",-35}");
            foreach (var g in groups)
                Console.WriteLine($"{g.Id,-5} {g.Course,-5} {g.DisplayName,-35}");

            Console.Write("\nВведите ID группы: ");
            if (!int.TryParse(Console.ReadLine(), out int groupId) || !_db.GroupExists(groupId))
            {
                ShowError("Группа не найдена.");
                return;
            }

            var students = _db.GetStudentsByGroup(groupId);
            if (!students.Any())
            {
                ShowInfo("В группе нет студентов.");
                return;
            }

            var group = _db.GetGroupById(groupId);
            Console.WriteLine($"\nСтуденты группы {group?.GroupDesignation}, курс {group?.CourseNumber}");
            Console.WriteLine($"{"ID",-5} {"ФИО",-35} {"Средний балл",-12}");
            
            foreach (var student in students)
            {
                var avg = _db.GetAverageGradeForStudent(student.Id);
                string avgStr = avg > 0 ? avg.ToString("F2") : "—";
                Console.WriteLine($"{student.Id,-5} {student.FullName(),-35} {avgStr,-12}");
            }
        }

        private void AddStudent()
        {
            var groups = _db.GetGroupsShortInfo();
            if (!groups.Any())
            {
                ShowError("Нет групп. Сначала создайте группу.");
                return;
            }

            Console.Write("Введите фамилию: ");
            string? lastName = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(lastName))
            {
                ShowError("Фамилия не может быть пустой.");
                return;
            }

            Console.Write("Введите имя: ");
            string? name = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                ShowError("Имя не может быть пустым.");
                return;
            }

            Console.Write("Введите отчество: ");
            string? midName = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(midName))
            {
                ShowError("Отчество не может быть пустым.");
                return;
            }

            Console.WriteLine("\nВыберите группу:");
            Console.WriteLine($"{"ID",-5} {"Курс",-5} {"Группа",-35}");
            foreach (var g in groups)
                Console.WriteLine($"{g.Id,-5} {g.Course,-5} {g.DisplayName,-35}");

            Console.Write("\nВведите ID группы: ");
            if (!int.TryParse(Console.ReadLine(), out int groupId) || !_db.GroupExists(groupId))
            {
                ShowError("Группа не найдена.");
                return;
            }

            try
            {
                var student = _db.CreateStudent(name, midName, lastName, groupId);
                _logger?.LogChange(ChangeType.Insert, ModelType.Student, student.Id);
                ShowSuccess($"Студент добавлен (ID: {student.Id})");
            }
            catch (Exception ex) { ShowError($"Ошибка: {ex.Message}"); }
        }

        private void EditStudent()
        {
            ShowAllStudents();
            Console.Write("\nВведите ID студента для редактирования: ");
            if (!int.TryParse(Console.ReadLine(), out int studentId) || !_db.StudentExists(studentId))
            {
                ShowError("Студент не найден.");
                return;
            }

            var student = _db.GetStudentById(studentId);
            if (student == null) return;

            WriteLineInColor("Нажмите Enter для пропуска обновления поля", ConsoleColor.Yellow);
            Console.Write($"Новая фамилия (текущая: {student.LastName}): ");
            string? lastName = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(lastName)) lastName = student.LastName;

            Console.Write($"Новое имя (текущее: {student.Name}): ");
            string? name = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(name)) name = student.Name;

            Console.Write($"Новое отчество (текущее: {student.MidName}): ");
            string? midName = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(midName)) midName = student.MidName;

            var groups = _db.GetGroupsShortInfo();
            Console.WriteLine("\nВыберите новую группу:");
            Console.WriteLine($"{"ID",-5} {"Курс",-5} {"Группа",-35}");
            foreach (var g in groups)
                Console.WriteLine($"{g.Id,-5} {g.Course,-5} {g.DisplayName,-35}");


            Console.Write($"ID группы (текущий: {student.GroupId}): ");
            if (!int.TryParse(Console.ReadLine(), out int groupId) || !_db.GroupExists(groupId))
                groupId = student.GroupId;

            try
            {
                if (_db.UpdateStudent(studentId, name, midName, lastName, groupId))
                {
                    _logger?.LogChange(ChangeType.Update, ModelType.Student, studentId);
                    ShowSuccess("Студент обновлён.");
                }
            }
            catch (Exception ex){ ShowError($"Ошибка: {ex.Message}"); }
        }

        private void DeleteStudent()
        {
            ShowAllStudents();
            Console.Write("\nВведите ID студента для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int studentId) || !_db.StudentExists(studentId))
            {
                ShowError("Студент не найден.");
                return;
            }

            var student = _db.GetStudentById(studentId);

            WriteLineInColor($"Удаление студента приведёт к удалению всех его оценок.", ConsoleColor.Yellow);
            if (ConfirmAction($"Удалить студента {student?.FullName()}?") == false) return;

            try
            {
                if (_db.DeleteStudent(studentId))
                {
                    _logger?.LogChange(ChangeType.Delete, ModelType.Student, studentId);
                    ShowSuccess("Студент удалён.");
                }
            }
            catch (Exception ex) { ShowError($"Ошибка: {ex.Message}"); }
        }

        private void ShowStudentInfo()
        {
            ShowAllStudents();
            Console.Write("\nВведите ID студента: ");
            if (!int.TryParse(Console.ReadLine(), out int studentId) || !_db.StudentExists(studentId))
            {
                ShowError("Студент не найден.");
                return;
            }

            var student = _db.GetStudentById(studentId);
            if (student == null) return;

            WriteLineInColor("\nИНФОРМАЦИЯ О СТУДЕНТЕ", ConsoleColor.Green);
            Console.WriteLine($"ФИО: {student.FullName()}");
            Console.WriteLine($"Группа: {student.Group?.CourseNumber} курс, {student.Group?.GroupDesignation}");
            Console.WriteLine($"Средний балл: {_db.GetAverageGradeForStudent(studentId):F2}");

            var grades = _db.GetGradesWithSubjects(studentId);
            if (grades.Any())
            {
                Console.WriteLine("Оценки:");
                foreach (var grade in grades)
                    Console.WriteLine($"  {grade.SubjectTitle}: {grade.GradeValue}");
            }
            else Console.WriteLine("\nОценок пока нет.");
        }
        #endregion

        #region SubjectManagement
        private void ManageSubjects()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                WriteLineInColor("УПРАВЛЕНИЕ ПРЕДМЕТАМИ", ConsoleColor.Yellow);
                Console.WriteLine("1. Показать все предметы");
                Console.WriteLine("2. Добавить предмет");
                Console.WriteLine("3. Редактировать предмет");
                Console.WriteLine("4. Удалить предмет");
                Console.WriteLine("0. Назад");
                Console.Write("\nВыберите пункт: ");

                var choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1": ShowAllSubjects(); break;
                    case "2": AddSubject(); break;
                    case "3": EditSubject(); break;
                    case "4": DeleteSubject(); break;
                    case "0": back = true; break;
                    default: ShowError("Неверный выбор."); break;
                }

                if (choice != "0")
                {
                    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                }
            }
        }

        private void ShowAllSubjects()
        {
            var subjects = _db.GetAllSubjects();
            if (!subjects.Any())
            {
                ShowInfo("Список предметов пуст.");
                return;
            }

            WriteLineInColor("\nСПИСОК ПРЕДМЕТОВ", ConsoleColor.Green);
            Console.WriteLine($"{"ID",-5} {"Название",-30}");
            
            foreach (var subject in subjects)
                Console.WriteLine($"{subject.Id,-5} {subject.Title,-30}");
        }

        private void AddSubject()
        {
            Console.Write("Введите название предмета: ");
            string? title = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                ShowError("Название не может быть пустым.");
                return;
            }

            try
            {
                var subject = _db.CreateSubject(title);
                _logger?.LogChange(ChangeType.Insert, ModelType.Subject, subject.Id);
                ShowSuccess($"Предмет добавлен (ID: {subject.Id})");
            }
            catch (Exception ex) { ShowError($"Ошибка: {ex.Message}"); }
        }

        private void EditSubject()
        {
            ShowAllSubjects();
            Console.Write("\nВведите ID предмета для редактирования: ");
            if (!int.TryParse(Console.ReadLine(), out int subjectId) || !_db.SubjectExists(subjectId))
            {
                ShowError("Предмет не найден.");
                return;
            }

            var subject = _db.GetSubjectById(subjectId);
            if (subject == null) return;

            Console.Write($"Новое название (текущее: {subject.Title}): ");
            string? newTitle = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(newTitle))
            {
                ShowError("Название не может быть пустым.");
                return;
            }

            try
            {
                if (_db.UpdateSubject(subjectId, newTitle))
                {
                    _logger?.LogChange(ChangeType.Update, ModelType.Subject, subjectId);
                    ShowSuccess("Предмет обновлён.");
                }
            }
            catch (Exception ex) { ShowError($"Ошибка: {ex.Message}"); }
        }

        private void DeleteSubject()
        {
            ShowAllSubjects();
            Console.Write("\nВведите ID предмета для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int subjectId) || !_db.SubjectExists(subjectId))
            {
                ShowError("Предмет не найден.");
                return;
            }

            var subject = _db.GetSubjectById(subjectId);
            WriteLineInColor($"Удалить предмет {subject?.Title}? Все оценки по нему будут удалены.", ConsoleColor.Red);
            if (ConfirmAction("Вы уверены?") == false) return;

            try
            {
                if (_db.DeleteSubject(subjectId))
                {
                    _logger?.LogChange(ChangeType.Delete, ModelType.Subject, subjectId);
                    ShowSuccess("Предмет удалён.");
                }
            }
            catch (Exception ex) { ShowError($"Ошибка: {ex.Message}"); }
        }
        #endregion

        #region GradeManagement
        private void ManageGrades()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                WriteLineInColor("УПРАВЛЕНИЕ ОЦЕНКАМИ", ConsoleColor.Yellow);
                Console.WriteLine("1. Показать оценки студента");
                Console.WriteLine("2. Добавить оценку");
                Console.WriteLine("3. Редактировать оценку");
                Console.WriteLine("4. Удалить оценку");
                Console.WriteLine("5. Средний балл студента по предмету");
                Console.WriteLine("0. Назад");
                Console.Write("\nВыберите пункт: ");

                var choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1": ShowStudentGrades(); break;
                    case "2": AddGrade(); break;
                    case "3": EditGrade(); break;
                    case "4": DeleteGrade(); break;
                    case "5": ShowStudentAverageBySubject(); break;
                    case "0": back = true; break;
                    default: ShowError("Неверный выбор."); break;
                }

                if (choice != "0")
                {
                    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                }
            }
        }

        private void ShowStudentGrades()
        {
            ShowStudentsShortInfo();

            Console.Write("\nВведите ID студента: ");
            if (!int.TryParse(Console.ReadLine(), out int studentId) || !_db.StudentExists(studentId))
            {
                ShowError("Студент не найден.");
                return;
            }

            var grades = _db.GetGradesWithSubjects(studentId);
            if (!grades.Any())
            {
                ShowInfo("У студента нет оценок.");
                return;
            }

            var student = _db.GetStudentById(studentId);
            WriteLineInColor($"\nОЦЕНКИ СТУДЕНТА {student?.FullName()}", ConsoleColor.Green);
            Console.WriteLine($"{"ID",-5} {"Предмет",-30} {"Оценка",-8}");

            float sum = 0f;
            foreach (var grade in grades)
            {
                sum += grade.GradeValue;
                Console.WriteLine($"{grade.Id,-5} {grade.SubjectTitle,-30} {grade.GradeValue,-8}");
            }
            Console.WriteLine($"\nСредний балл: {sum/grades.Count:F2}");
        }

        private void AddGrade()
        {
            ShowStudentsShortInfo();

            Console.Write("\nВведите ID студента: ");
            if (!int.TryParse(Console.ReadLine(), out int studentId) || !_db.StudentExists(studentId))
            {
                ShowError("Студент не найден.");
                return;
            }

            var subjects = _db.GetSubjectsShortInfo();
            if (!subjects.Any())
            {
                ShowError("Нет предметов.");
                return;
            }

            Console.WriteLine("\nПредметы:");
            Console.WriteLine($"{"ID",-5} {"Название",-15}");

            foreach (var s in subjects)
                Console.WriteLine($"{s.Id,-5} {s.Title,-15}");

            Console.Write("Введите ID предмета: ");
            if (!int.TryParse(Console.ReadLine(), out int subjectId) || !_db.SubjectExists(subjectId))
            {
                ShowError("Предмет не найден.");
                return;
            }

            Console.Write("Введите оценку (2-5): ");
            if (!int.TryParse(Console.ReadLine(), out int gradeValue) || gradeValue < 2 || gradeValue > 5)
            {
                ShowError("Оценка должна быть от 2 до 5.");
                return;
            }

            try
            {
                var grade = _db.AddGrade(studentId, subjectId, gradeValue);
                _logger?.LogChange(ChangeType.Insert, ModelType.Grade, grade.Id);
                ShowSuccess("Оценка добавлена.");
            }
            catch (Exception ex) { ShowError($"Ошибка: {ex.Message}"); }
        }

        private void EditGrade()
        {
            ShowStudentsShortInfo();

            Console.Write("\nВведите ID студента: ");
            if (!int.TryParse(Console.ReadLine(), out int studentId) || !_db.StudentExists(studentId))
            {
                ShowError("Студент не найден.");
                return;
            }

            var grades = _db.GetGradesWithSubjects(studentId);
            if (!grades.Any())
            {
                ShowInfo("У студента нет оценок.");
                return;
            }

            Console.WriteLine("\nОценки студента:");
            Console.WriteLine($"{"ID",-5} {"Предмет",-15} {"Оценка",-5}");

            foreach (var g in grades)
                Console.WriteLine($"{g.Id,-5} {g.SubjectTitle,-15} {g.GradeValue,-5}");

            Console.Write("\nВведите ID оценки для редактирования: ");
            if (!int.TryParse(Console.ReadLine(), out int gradeId))
            {
                ShowError("Некорректный ID.");
                return;
            }

            Console.Write("Новая оценка (2-5): ");
            if (!int.TryParse(Console.ReadLine(), out int newValue) || newValue < 2 || newValue > 5)
            {
                ShowError("Оценка должна быть от 2 до 5.");
                return;
            }

            try
            {
                if (_db.UpdateGrade(gradeId, newValue))
                {
                    _logger?.LogChange(ChangeType.Update, ModelType.Grade, gradeId);
                    ShowSuccess("Оценка обновлена.");
                }
                else { ShowError("Оценка не найдена."); }
            }
            catch (Exception ex) { ShowError($"Ошибка: {ex.Message}"); }
        }

        private void DeleteGrade()
        {
            ShowStudentsShortInfo();

            Console.Write("\nВведите ID студента: ");
            if (!int.TryParse(Console.ReadLine(), out int studentId) || !_db.StudentExists(studentId))
            {
                ShowError("Студент не найден.");
                return;
            }

            var grades = _db.GetGradesWithSubjects(studentId);
            if (!grades.Any())
            {
                ShowInfo("У студента нет оценок.");
                return;
            }

            Console.WriteLine("\nОценки студента:");
            Console.WriteLine($"{"ID",-5} {"Предмет",-15} {"Оценка",-5}");

            foreach (var g in grades)
                Console.WriteLine($"{g.Id,-5} {g.SubjectTitle,-15} {g.GradeValue,-5}");

            Console.Write("\nВведите ID оценки для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int gradeId))
            {
                ShowError("Некорректный ID.");
                return;
            }

            if (ConfirmAction("Удалить оценку?") == false) return;

            try
            {
                if (_db.DeleteGrade(gradeId))
                {
                    _logger?.LogChange(ChangeType.Delete, ModelType.Grade, gradeId);
                    ShowSuccess("Оценка удалена.");
                }
                else { ShowError("Оценка не найдена."); }
            }
            catch (Exception ex) { ShowError($"Ошибка: {ex.Message}"); }
        }

        private void ShowStudentAverageBySubject()
        {
            ShowStudentsShortInfo();

            Console.Write("\nВведите ID студента: ");
            if (!int.TryParse(Console.ReadLine(), out int studentId) || !_db.StudentExists(studentId))
            {
                ShowError("Студент не найден.");
                return;
            }

            var subjects = _db.GetSubjectsShortInfo();
            if (!subjects.Any())
            {
                ShowError("Нет предметов.");
                return;
            }

            Console.WriteLine("\nПредметы:");
            Console.WriteLine($"{"ID",-5} {"Название",-15}");

            foreach (var s in subjects)
                Console.WriteLine($"{s.Id,-5} {s.Title,-15}");

            Console.Write("Введите ID предмета: ");
            if (!int.TryParse(Console.ReadLine(), out int subjectId) || !_db.SubjectExists(subjectId))
            {
                ShowError("Предмет не найден.");
                return;
            }

            var avg = _db.GetAverageGradeForStudentBySubject(studentId, subjectId);
            var student = _db.GetStudentById(studentId);
            var subject = _db.GetSubjectById(subjectId);

            if (avg > 0)
                ShowInfo($"Средний балл {student?.FullName()} по предмету {subject?.Title}: {avg:F2}");
            else
                ShowInfo($"У студента нет оценок по предмету {subject?.Title}.");
        }
        #endregion

        #region BinaryLog
        private void ShowBinaryLog()
        {
            if (_logger == null)
            {
                ShowInfo("Бинарное логирование не включено.");
                return;
            }

            Console.Write("Сколько последних записей показать? (0 - все): ");
            if (!int.TryParse(Console.ReadLine(), out int count) || count < 0)
                count = 8;

            try
            {
                List<ChangeRecord> records;
                if (count == 0)
                    records = _logger.ReadAllRecords();
                else
                    records = _logger.ReadLastRecords(count);

                if (!records.Any())
                {
                    ShowInfo("Лог пуст.");
                    return;
                }

                WriteLineInColor($"\nПоследние {records.Count} изменений", ConsoleColor.Green);
                Console.WriteLine($"{"Дата",-25} {"Тип",-10} {"Сущность",-12} {"ID",-8}");
                
                foreach (var record in records)
                {
                    var date = new DateTime(record.TimestampTicks, DateTimeKind.Utc).ToLocalTime();
                    string dateStr = date.ToString("yyyy-MM-dd HH:mm:ss");
                    Console.WriteLine($"{dateStr,-25} {record.Type,-10} {record.Model,-12} {record.EntityId,-8}");
                }
            }
            catch (Exception ex) { ShowError($"Ошибка чтения лога: {ex.Message}"); }
        }
        #endregion

        private bool ConfirmAction(string actionMessage)
        {
            Console.Write($"{actionMessage} (y/n): ");
            var input = Console.ReadLine()?.ToLower();
            if (input == "y" || input == "н") return true;
            return false;
        }

        private void WriteLineInColor(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        private void ShowSuccess(string message) => WriteLineInColor($"✓ {message}", ConsoleColor.Green);

        private void ShowError(string message) => WriteLineInColor($"Error: {message}", ConsoleColor.Red);

        private void ShowInfo(string message) => WriteLineInColor($"Info: {message}", ConsoleColor.Cyan);

    }
}

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Server
{
    class ClientObject
    {
        DB dataBase = new DB();

        protected internal string Id { get; private set; }
        protected internal NetworkStream Stream { get; private set; }
        string userName;
        string computerName;
        int computerCode;
        TcpClient client;
        ServerObject server; // объект сервера

        public ClientObject(TcpClient tcpClient, ServerObject serverObject)
        {
            Id = Guid.NewGuid().ToString();
            client = tcpClient;
            server = serverObject;
            serverObject.AddConnection(this);
        }

        public void Process()
        {
            try
            {
                Stream = client.GetStream();
                string message = "";
                // в бесконечном цикле получаем сообщения от клиента
                while (true)
                {
                    try
                    {
                        message = GetMessage();
                        string[] arr = message.Split(new char[] { '!' });
                        switch (arr[0])
                        {
                            case "registration":
                                {
                                    //запрос на добавление
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    dataBase.openConnection();
                                    var login = arr1[0];
                                    var password = arr1[1];
                                    var queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT COUNT(*) FROM Users_List WHERE user_login = '{login}'";
                                    var command = new SqlCommand(queryString, dataBase.getConnection());
                                    int rowCount = (int)command.ExecuteScalar();
                                    if (rowCount == 0)
                                    {
                                        var addQuery = $"insert into Users_List (user_login, user_password, position) values ('{login}','{password}','гість'); COMMIT TRANSACTION;";
                                        command = new SqlCommand(addQuery, dataBase.getConnection());
                                        command.ExecuteNonQuery();
                                        message = "successful_registration!";
                                    }
                                    else
                                    {
                                        message = "failed_registration!";
                                    }
                                    dataBase.closeConnection();
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "login_in":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    dataBase.openConnection();
                                    var login = arr1[0];
                                    var password = arr1[1];
                                    var queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT COUNT(*) FROM Users_List WHERE user_login = '{login}' AND user_password = '{password}'; COMMIT TRANSACTION;";
                                    var command = new SqlCommand(queryString, dataBase.getConnection());
                                    int rowCount = (int)command.ExecuteScalar();
                                    if (rowCount == 1)
                                    {
                                        message = "successful_login_in!";
                                    }
                                    else
                                    {
                                        message = "failed_login_in!";
                                    }
                                    dataBase.closeConnection();
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_position":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    dataBase.openConnection();
                                    var login = arr1[0];
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select position from Users_List WHERE user_login = '{login}'; COMMIT TRANSACTION;";
                                    var command = new SqlCommand(queryString, dataBase.getConnection());
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_position!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0);
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_personal_information":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    dataBase.openConnection();
                                    if (arr1[1] == "студент")
                                    {
                                        string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select Students.student_surname, Students.student_first_name, Students.student_patronymic_name, Students.group_cipher, Groups.curator_surname, Groups.curator_first_name, Groups.curator_patronymic_name, Students.education_form, Students.student_email, Students.student_phone, Students.student_street, Students.student_house, Students.student_city, Students.student_country from Students " +
                                            $"LEFT OUTER JOIN Groups ON Students.group_cipher = Groups.group_cipher WHERE Students.student_login = '{arr1[0]}'; COMMIT TRANSACTION;";
                                        var command = new SqlCommand(queryString, dataBase.getConnection());
                                        SqlDataReader reader = command.ExecuteReader();
                                        message = "give_personal_information!";
                                        while (reader.Read())
                                        {
                                            message += reader.GetString(0) + " " + reader.GetString(1) + " " + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetString(4) + " " + reader.GetString(5) + " " + reader.GetString(6) + ";" + reader.GetString(7) + ";" + reader.GetString(8) + ";" + reader.GetInt32(9) + ";" + reader.GetString(10) + ", " + reader.GetString(11) + ", " + reader.GetString(12) + ", " + reader.GetString(13);
                                        }
                                        reader.Close();
                                    }
                                    else
                                    {
                                        string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select Lecturers.lecturer_surname, Lecturers.lecturer_first_name, Lecturers.lecturer_patronymic_name, Lecturers.academic_degree, Lecturers.department_name, Groups.group_cipher, Lecturers.lecturer_email, Lecturers.lecturer_phone, Lecturers.lecturer_street, Lecturers.lecturer_house, Lecturers.lecturer_city, Lecturers.lecturer_country from Lecturers " +
                                            $"LEFT OUTER JOIN Groups ON Lecturers.lecturer_surname = Groups.curator_surname AND Lecturers.lecturer_first_name = Groups.curator_first_name AND Lecturers.lecturer_patronymic_name = Groups.curator_patronymic_name WHERE Lecturers.lecturer_login = '{arr1[0]}'; COMMIT TRANSACTION;";
                                        var command = new SqlCommand(queryString, dataBase.getConnection());
                                        SqlDataReader reader = command.ExecuteReader();
                                        message = "give_personal_information!";
                                        while (reader.Read())
                                        {
                                            try
                                            {
                                                message += reader.GetString(0) + " " + reader.GetString(1) + " " + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetString(4) + ";" + reader.GetString(5) + ";" + reader.GetString(6) + ";" + reader.GetInt32(7) + ";" + reader.GetString(8) + ", " + reader.GetString(9) + ", " + reader.GetString(10) + ", " + reader.GetString(11);
                                            }
                                            catch
                                            {
                                                message += reader.GetString(0) + " " + reader.GetString(1) + " " + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetString(4) + ";" + "-" + ";" + reader.GetString(6) + ";" + reader.GetInt32(7) + ";" + reader.GetString(8) + ", " + reader.GetString(9) + ", " + reader.GetString(10) + ", " + reader.GetString(11);
                                            }
                                        }
                                        reader.Close();
                                    }
                                    dataBase.closeConnection();
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_selected_elective_disciplines_table":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT Elective_Disciplines.discipline_cipher, Elective_Disciplines.discipline_name, Elective_Disciplines.lecturer_surname, Elective_Disciplines.lecturer_first_name, Elective_Disciplines.lecturer_patronymic_name, Disciplines_Selection.semester FROM Elective_Disciplines " +
                                        $"LEFT OUTER JOIN Disciplines_Selection ON Disciplines_Selection.elective_discipline_cipher = Elective_Disciplines.discipline_cipher " +
                                        $"LEFT OUTER JOIN Students ON Students.student_surname = Disciplines_Selection.student_surname AND Students.student_first_name = Disciplines_Selection.student_first_name AND Students.student_patronymic_name = Disciplines_Selection.student_patronymic_name WHERE Students.student_login = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_selected_elective_disciplines_table!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetString(4) + ";" + reader.GetInt32(5) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_selected_elective_disciplines_table!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_all_students_result_table":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT General_Disciplines.discipline_name, General_Disciplines.lecturer_surname, General_Disciplines.lecturer_first_name, General_Disciplines.lecturer_patronymic_name, Assessments_Results.points, Assessments_Results.assessments_date FROM Assessments_Results " +
                                        $"LEFT OUTER JOIN General_Disciplines ON General_Disciplines.discipline_name = Assessments_Results.general_discipline_name WHERE Assessments_Results.student_surname = '{arr1[0]}' and Assessments_Results.student_first_name = '{arr1[1]}' and Assessments_Results.student_patronymic_name = '{arr1[2]}' and Assessments_Results.general_discipline_name != NULL; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_all_students_result_table!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";диф. залік;" + reader.GetInt32(4) + ";" + reader.GetDateTime(5) + "|";
                                    }
                                    reader.Close();

                                    queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT Elective_Disciplines.discipline_name, Elective_Disciplines.lecturer_surname, Elective_Disciplines.lecturer_first_name, Elective_Disciplines.lecturer_patronymic_name, Assessments_Results.points, Assessments_Results.assessments_date FROM Assessments_Results " +
                                        $"LEFT OUTER JOIN Elective_Disciplines ON Elective_Disciplines.discipline_cipher = Assessments_Results.elective_discipline_cipher WHERE Assessments_Results.student_surname = '{arr1[0]}' and Assessments_Results.student_first_name = '{arr1[1]}' and Assessments_Results.student_patronymic_name = '{arr1[2]}' and Assessments_Results.elective_discipline_cipher != NULL; COMMIT TRANSACTION;";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";диф. залік;" + reader.GetInt32(4) + ";" + reader.GetDateTime(5) + "|";
                                    }
                                    reader.Close();

                                    queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT General_Disciplines.discipline_name, General_Disciplines.lecturer_surname, General_Disciplines.lecturer_first_name, General_Disciplines.lecturer_patronymic_name, Exam_Results.points, Exam_Results.exam_date FROM Exam_Results " +
                                        $"LEFT OUTER JOIN General_Disciplines ON General_Disciplines.discipline_name = Exam_Results.general_discipline_name WHERE Exam_Results.student_surname = '{arr1[0]}' and Exam_Results.student_first_name = '{arr1[1]}' and Exam_Results.student_patronymic_name = '{arr1[2]}'; COMMIT TRANSACTION;";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";екзамен;" + reader.GetInt32(4) + ";" + reader.GetDateTime(5) + "|";
                                    }
                                    reader.Close();

                                    queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT General_Disciplines.discipline_name, General_Disciplines.lecturer_surname, General_Disciplines.lecturer_first_name, General_Disciplines.lecturer_patronymic_name, Exam_Rearrangement.points, Exam_Rearrangement.rearrangement_exam_date FROM Exam_Rearrangement " +
                                        $"LEFT OUTER JOIN General_Disciplines ON General_Disciplines.discipline_name = Exam_Rearrangement.general_discipline_name WHERE Exam_Rearrangement.student_surname = '{arr1[0]}' and Exam_Rearrangement.student_first_name = '{arr1[1]}' and Exam_Rearrangement.student_patronymic_name = '{arr1[2]}'; COMMIT TRANSACTION;";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";перескл. екз.;" + reader.GetInt32(4) + ";" + reader.GetDateTime(5) + "|";
                                    }
                                    reader.Close();

                                    dataBase.closeConnection();
                                    if (message != "give_all_students_result_table!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_selected_disciplines_names":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT DISTINCT Elective_Disciplines.discipline_name FROM Disciplines_Selection " +
                                        $"LEFT OUTER JOIN Elective_Disciplines ON Disciplines_Selection.elective_discipline_cipher = Elective_Disciplines.discipline_cipher " +
                                        $"LEFT OUTER JOIN Lecturers ON Lecturers.lecturer_surname = Elective_Disciplines.lecturer_surname AND Lecturers.lecturer_first_name = Elective_Disciplines.lecturer_first_name AND Lecturers.lecturer_patronymic_name = Elective_Disciplines.lecturer_patronymic_name WHERE Lecturers.lecturer_login = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_selected_disciplines_names!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_selected_disciplines_names!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_all_selected_disciplines_names":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT DISTINCT Elective_Disciplines.discipline_name FROM Disciplines_Selection " +
                                        $"INNER JOIN Elective_Disciplines ON Disciplines_Selection.elective_discipline_cipher = Elective_Disciplines.discipline_cipher; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_all_selected_disciplines_names!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_all_selected_disciplines_names!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_teach_general_disciplines_table":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ' ' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT discipline_name, hours_number, semester, evaluation_form FROM General_Disciplines WHERE lecturer_surname = '{arr1[0]}' AND lecturer_first_name = '{arr1[1]}' AND lecturer_patronymic_name = '{arr1[2]}';";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_teach_general_disciplines_table!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetInt32(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + "|";
                                    }
                                    reader.Close();
                                    queryString = $"SELECT discipline_name, hours_number, semester FROM Elective_Disciplines WHERE lecturer_surname = '{arr1[0]}' AND lecturer_first_name = '{arr1[1]}' AND lecturer_patronymic_name = '{arr1[2]}'; COMMIT TRANSACTION;";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetInt32(1) + ";" + reader.GetString(2) + ";" + "диф. залік*" + "|";
                                    }
                                    dataBase.closeConnection();
                                    if (message != "give_teach_general_disciplines_table!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_elective_disciplines_names":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT DISTINCT Elective_Disciplines.discipline_name FROM Disciplines_Selection " +
                                        $"LEFT OUTER JOIN Elective_Disciplines ON Disciplines_Selection.elective_discipline_cipher = Elective_Disciplines.discipline_cipher " +
                                        $"LEFT OUTER JOIN Lecturers ON Lecturers.lecturer_surname = Elective_Disciplines.lecturer_surname AND Lecturers.lecturer_first_name = Elective_Disciplines.lecturer_first_name AND Lecturers.lecturer_patronymic_name = Elective_Disciplines.lecturer_patronymic_name WHERE Lecturers.department_name = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_elective_disciplines_names!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_elective_disciplines_names!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_rating_table":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string stream = arr1[0].Substring(0, Math.Min(arr1[0].Length, 5));
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT Rating_Table.* FROM Rating_Table " +
                                        $"LEFT OUTER JOIN Students ON Students.student_surname = Rating_Table.student_surname AND Students.student_first_name = Rating_Table.student_first_name AND Students.student_patronymic_name = Rating_Table.student_patronymic_name WHERE Students.group_cipher LIKE '{stream}%'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_rating_table!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetInt32(3) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_rating_table!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_students_names":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select student_surname, student_first_name, student_patronymic_name from Students WHERE group_cipher = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_students_names!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + " " + reader.GetString(1) + " " + reader.GetString(2) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_students_names!")
                                        message = message.Remove(message.Length - 1);
                                    try
                                    {
                                        message += "!" + arr[2];
                                    }
                                    catch
                                    {
                                    }
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_departments_names":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT department_name FROM Departments WHERE faculty_name = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_departments_names!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_departments_names!")
                                        message = message.Remove(message.Length - 1);
                                    message += "!" + arr[2];
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_groups_names":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT Groups.group_cipher FROM Groups " +
                                        $"LEFT OUTER JOIN Lecturers ON Lecturers.lecturer_surname = Groups.curator_surname AND Lecturers.lecturer_first_name = Groups.curator_first_name AND Lecturers.lecturer_patronymic_name = Groups.curator_patronymic_name WHERE Lecturers.department_name = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_groups_names!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_groups_names!")
                                        message = message.Remove(message.Length - 1);
                                    message += "!" + arr[2];
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_faculty_name":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = "";
                                    if (arr1[1] != "студент")
                                    {
                                        queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT Departments.faculty_name FROM Departments " +
                                            $"LEFT OUTER JOIN Lecturers ON Lecturers.department_name = Departments.department_name WHERE Lecturers.lecturer_login = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    }
                                    else
                                    {
                                        queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT Departments.faculty_name FROM Departments " +
                                            $"LEFT OUTER JOIN Lecturers ON Lecturers.department_name = Departments.department_name " +
                                            $"LEFT OUTER JOIN Groups ON Groups.curator_surname = Lecturers.lecturer_surname and Groups.curator_first_name = Lecturers.lecturer_first_name and Groups.curator_patronymic_name = Lecturers.lecturer_patronymic_name " +
                                            $"LEFT OUTER JOIN Students ON Students.group_cipher = Groups.group_cipher WHERE Students.student_login = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    }
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_faculty_name!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0);
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_FEC_table":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    dataBase.openConnection();
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT course FROM Groups WHERE group_cipher = '{arr1[1]}';";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    SqlDataReader reader = command.ExecuteReader();
                                    int course = 0;
                                    while (reader.Read())
                                    {
                                        course = reader.GetInt32(0) + 1;
                                    }
                                    reader.Close();
                                    queryString = $"SELECT * FROM Elective_Disciplines " +
                                        $"LEFT OUTER JOIN Lecturers ON Lecturers.lecturer_surname = Elective_Disciplines.lecturer_surname AND Lecturers.lecturer_first_name = Elective_Disciplines.lecturer_first_name AND Lecturers.lecturer_patronymic_name = Elective_Disciplines.lecturer_patronymic_name " +
                                        $"LEFT OUTER JOIN Departments ON Departments.department_name = Lecturers.department_name WHERE Elective_Disciplines.discipline_cipher LIKE '%ф%' AND Departments.faculty_name = '{arr1[0]}' AND Elective_Disciplines.status = 'available' AND Elective_Disciplines.course = '{course}'; COMMIT TRANSACTION;";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    message = "give_FEC_table!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetString(4) + ";" + reader.GetInt32(5) + ";" + reader.GetString(6) + ";" + reader.GetInt32(8) + ";" + reader.GetString(9) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_FEC_table!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_UEC_table":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    dataBase.openConnection();
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT course FROM Groups WHERE group_cipher = '{arr1[1]}';";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    SqlDataReader reader = command.ExecuteReader();
                                    int course = 0;
                                    while (reader.Read())
                                    {
                                        course = reader.GetInt32(0) + 1;
                                    }
                                    reader.Close();
                                    queryString = $"SELECT * FROM Elective_Disciplines " +
                                        $"LEFT OUTER JOIN Lecturers ON Lecturers.lecturer_surname = Elective_Disciplines.lecturer_surname AND Lecturers.lecturer_first_name = Elective_Disciplines.lecturer_first_name AND Lecturers.lecturer_patronymic_name = Elective_Disciplines.lecturer_patronymic_name " +
                                        $"LEFT OUTER JOIN Departments ON Departments.department_name = Lecturers.department_name WHERE Elective_Disciplines.discipline_cipher LIKE '%у%' AND Elective_Disciplines.status = 'available' AND Elective_Disciplines.course = '{course}'; COMMIT TRANSACTION;";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    reader = command.ExecuteReader();
                                    message = "give_UEC_table!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetString(4) + ";" + reader.GetInt32(5) + ";" + reader.GetString(6) + ";" + reader.GetInt32(8) + ";" + reader.GetString(9) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_UEC_table!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_sorted_students":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select * from Students WHERE group_cipher = '{arr1[0]}' ORDER BY student_surname; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_sorted_students!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetString(4) + ";" + reader.GetString(5) + ";" + reader.GetString(6) + ";" + reader.GetString(7) + ";" + reader.GetString(8) + ";" + reader.GetString(9) + ";" + reader.GetString(10) + ";" + reader.GetString(11) + ";" + reader.GetString(12) + ";" + reader.GetInt32(13) + ";" + reader.GetString(14) + ";" + reader.GetString(15) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_sorted_students!")
                                        message = message.Remove(message.Length - 1);
                                    message += "!" + arr[2];
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_university_activities":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select activity_name from University_Activities ORDER BY activity_name; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_university_activities!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_university_activities!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_grouped_students":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select education_form, COUNT(*) as student_count from Students WHERE group_cipher = '{arr1[0]}' GROUP BY education_form; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_grouped_students!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetInt32(1) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_grouped_students!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_foreign_students":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select * from Students WHERE group_cipher = '{arr1[0]}' AND student_current_country <> 'Україна'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_foreign_students!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetString(4) + ";" + reader.GetString(5) + ";" + reader.GetString(6) + ";" + reader.GetString(7) + ";" + reader.GetString(8) + ";" + reader.GetString(9) + ";" + reader.GetString(10) + ";" + reader.GetString(11) + ";" + reader.GetString(12) + ";" + reader.GetInt32(13) + ";" + reader.GetString(14) + ";" + reader.GetString(15) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_foreign_students!")
                                        message = message.Remove(message.Length - 1);
                                    message += "!" + arr[2];
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_active_students":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select Students.student_surname, Students.student_first_name, Students.student_patronymic_name from Students " +
                                        $"INNER JOIN Student_Activities ON Students.student_surname = Student_Activities.student_surname AND Students.student_first_name = Student_Activities.student_first_name AND Students.student_patronymic_name = Student_Activities.student_patronymic_name WHERE group_cipher = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_active_students!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_active_students!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_student_selected_disciplines":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ' ' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select Elective_Disciplines.discipline_name from Disciplines_Selection " +
                                        $"LEFT OUTER JOIN Elective_Disciplines ON Disciplines_Selection.elective_discipline_cipher = Elective_Disciplines.discipline_cipher " +
                                        $"WHERE Disciplines_Selection.student_surname = '{arr1[0]}' AND Disciplines_Selection.student_first_name = '{arr1[1]}' AND Disciplines_Selection.student_patronymic_name = '{arr1[2]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_student_selected_disciplines!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_student_selected_disciplines!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_semester_department_selected_disciplines":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT DISTINCT Elective_Disciplines.discipline_name FROM Disciplines_Selection " +
                                        $"LEFT OUTER JOIN Elective_Disciplines ON Elective_Disciplines.discipline_cipher = Disciplines_Selection.elective_discipline_cipher " +
                                        $"LEFT OUTER JOIN Lecturers ON Lecturers.lecturer_surname = Elective_Disciplines.lecturer_surname AND Lecturers.lecturer_first_name = Elective_Disciplines.lecturer_first_name AND Lecturers.lecturer_patronymic_name = Elective_Disciplines.lecturer_patronymic_name WHERE Disciplines_Selection.semester = '{arr1[0]}' AND Lecturers.department_name = '{arr1[1]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_semester_department_selected_disciplines!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_semester_department_selected_disciplines!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_semester_faculty_selected_disciplines":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT DISTINCT Elective_Disciplines.discipline_name FROM Disciplines_Selection " +
                                        $"LEFT OUTER JOIN Elective_Disciplines ON Elective_Disciplines.discipline_cipher = Disciplines_Selection.elective_discipline_cipher " +
                                        $"LEFT OUTER JOIN Lecturers ON Lecturers.lecturer_surname = Elective_Disciplines.lecturer_surname AND Lecturers.lecturer_first_name = Elective_Disciplines.lecturer_first_name AND Lecturers.lecturer_patronymic_name = Elective_Disciplines.lecturer_patronymic_name " +
                                        $"LEFT OUTER JOIN Departments ON Departments.department_name = Lecturers.department_name WHERE Disciplines_Selection.semester = '{arr1[0]}' AND Departments.faculty_name = '{arr1[1]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_semester_department_selected_disciplines!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_semester_department_selected_disciplines!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_students_chosen_selected_discipline":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select Students.* from Students " +
                                        $"LEFT OUTER JOIN Disciplines_Selection ON Disciplines_Selection.student_surname = Students.student_surname AND Disciplines_Selection.student_first_name = Students.student_first_name AND Disciplines_Selection.student_patronymic_name = Students.student_patronymic_name " +
                                        $"LEFT OUTER JOIN Elective_Disciplines ON Elective_Disciplines.discipline_cipher = Disciplines_Selection.elective_discipline_cipher WHERE Elective_Disciplines.discipline_name = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_students_chosen_selected_discipline!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetString(4) + ";" + reader.GetString(5) + ";" + reader.GetString(6) + ";" + reader.GetString(7) + ";" + reader.GetString(8) + ";" + reader.GetString(9) + ";" + reader.GetString(10) + ";" + reader.GetString(11) + ";" + reader.GetString(12) + ";" + reader.GetInt32(13) + ";" + reader.GetString(14) + ";" + reader.GetString(15) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_students_chosen_selected_discipline!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_general_assessments_results_table":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select * from Assessments_Results WHERE general_discipline_name = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_general_assessments_results_table!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetString(4) + ";" + reader.GetInt32(6) + ";" + reader.GetString(7) + ";" + reader.GetDateTime(8) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_general_assessments_results_table!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_student_activities_table":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select * from Student_Activities " +
                                        $"LEFT OUTER JOIN University_Activities ON University_Activities.activity_code = Student_Activities.activity_code WHERE University_Activities.activity_name = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_student_activities_table!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetInt32(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetInt32(4) + ";" + reader.GetDateTime(5) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_student_activities_table!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_elective_assessments_results_table":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select Assessments_Results.* from Assessments_Results " +
                                        $"LEFT OUTER JOIN Elective_Disciplines ON Elective_Disciplines.discipline_cipher = Assessments_Results.elective_discipline_cipher WHERE Elective_Disciplines.discipline_name = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_elective_assessments_results_table!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetString(5) + ";" + reader.GetInt32(6) + ";" + reader.GetString(7) + ";" + reader.GetDateTime(8) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_elective_assessments_results_table!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_students_of_selective_disciplines":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select Disciplines_Selection.student_surname, Disciplines_Selection.student_first_name, Disciplines_Selection.student_patronymic_name from Disciplines_Selection " +
                                        $"LEFT OUTER JOIN Elective_Disciplines ON Elective_Disciplines.discipline_cipher = Disciplines_Selection.elective_discipline_cipher WHERE Elective_Disciplines.discipline_name = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_students_of_selective_disciplines!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(1) + " " + reader.GetString(2) + " " + reader.GetString(3) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_students_of_selective_disciplines!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_exam_results_table":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select * from Exam_Results WHERE general_discipline_name = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_exam_results_table!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetString(4) + ";" + reader.GetInt32(5) + ";" + reader.GetDateTime(6) + ";" + reader.GetString(7) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_exam_results_table!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_exam_rearrangement_table":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select * from Exam_Rearrangement WHERE general_discipline_name = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_exam_rearrangement_table!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetString(4) + ";" + reader.GetInt32(5) + ";" + reader.GetDateTime(6) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_exam_rearrangement_table!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_teachers_journal_table":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select Students.* from Students " +
                                        $"LEFT OUTER JOIN Groups ON Groups.group_cipher = Students.group_cipher WHERE Groups.group_cipher = '{arr1[0]}' ORDER BY Students.surname; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_teachers_journal_table!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(4) + ";" + reader.GetInt32(5) + ";" + reader.GetInt32(6) + ";" + reader.GetInt32(7) + ";" + reader.GetInt32(8) + ";" + reader.GetInt32(13) + ";" + reader.GetInt32(14) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_teachers_journal_table!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "if_elections_available":
                                {
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT COUNT(*) FROM Disciplines_Selection; COMMIT TRANSACTION;";
                                    var command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    int rowCount = (int)command.ExecuteScalar();
                                    message = "return_elections_available!";
                                    if (rowCount != 0)
                                    {
                                        var addQuery = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT TOP 1 status FROM Disciplines_Selection; COMMIT TRANSACTION;";
                                        command = new SqlCommand(addQuery, dataBase.getConnection());
                                        SqlDataReader reader = command.ExecuteReader();
                                        while (reader.Read())
                                        {
                                            message += reader.GetString(0);
                                        }
                                        reader.Close();
                                    }
                                    else
                                    {
                                        message += "awaits";
                                    }
                                    dataBase.closeConnection();
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_disciplines_chosen_by_student":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select elective_discipline_cipher, semester, kind from Disciplines_Selection WHERE student_surname = '{arr1[0]}' AND student_first_name = '{arr1[1]}' AND student_patronymic_name = '{arr1[2]}' AND kind = 'ФВК' AND semester = 1;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_disciplines_chosen_by_student!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetInt32(1) + ";" + reader.GetString(2) + "|";
                                    }
                                    reader.Close();
                                    queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select elective_discipline_cipher, semester, kind from Disciplines_Selection WHERE student_surname = '{arr1[0]}' AND student_first_name = '{arr1[1]}' AND student_patronymic_name = '{arr1[2]}' AND kind = 'ФВК' AND semester = 2;";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetInt32(1) + ";" + reader.GetString(2) + "|";
                                    }
                                    reader.Close();
                                    queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select elective_discipline_cipher, semester, kind from Disciplines_Selection WHERE student_surname = '{arr1[0]}' AND student_first_name = '{arr1[1]}' AND student_patronymic_name = '{arr1[2]}' AND kind = 'УВК' AND semester = 1;";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetInt32(1) + ";" + reader.GetString(2) + "|";
                                    }
                                    reader.Close();
                                    queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select elective_discipline_cipher, semester, kind from Disciplines_Selection WHERE student_surname = '{arr1[0]}' AND student_first_name = '{arr1[1]}' AND student_patronymic_name = '{arr1[2]}' AND kind = 'УВК' AND semester = 2;";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetInt32(1) + ";" + reader.GetString(2) + "|";
                                    }
                                    reader.Close();
                                    if (message != "give_disciplines_chosen_by_student!")
                                    {
                                        message = message.Remove(message.Length - 1);
                                        message += "!" + arr[2] + "!" + arr[3] + "!" + arr[4];
                                    }
                                    else
                                    {
                                        message += "|!" + arr[2] + "!" + arr[3] + "!" + arr[4];
                                    }

                                    queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select Groups.fec_amount, Groups.uec_amount from Groups " +
                                            $"LEFT OUTER JOIN Students ON Students.group_cipher = Groups.group_cipher where Students.student_surname = '{arr1[0]}' and Students.student_first_name = '{arr1[1]}' and Students.student_patronymic_name = '{arr1[2]}'; COMMIT TRANSACTION;";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    int fec_number = 0;
                                    int uec_number = 0;
                                    while (reader.Read())
                                    {
                                        fec_number = reader.GetInt32(0);
                                        uec_number = reader.GetInt32(1);
                                    }
                                    reader.Close();

                                    queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select COUNT(*) from Disciplines_Selection where student_surname = '{arr1[0]}' and student_first_name = '{arr1[1]}' and student_patronymic_name = '{arr1[2]}' and kind = 'ФВК'; COMMIT TRANSACTION;";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    int std_fec_number = 0;
                                    while (reader.Read())
                                    {
                                        std_fec_number = reader.GetInt32(0);
                                    }
                                    reader.Close();

                                    queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select COUNT(*) from Disciplines_Selection where student_surname = '{arr1[0]}' and student_first_name = '{arr1[1]}' and student_patronymic_name = '{arr1[2]}' and kind = 'УВК'; COMMIT TRANSACTION;";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    int std_uec_number = 0;
                                    while (reader.Read())
                                    {
                                        std_uec_number = reader.GetInt32(0);
                                    }
                                    reader.Close();

                                    message += "!" + (fec_number - std_fec_number) + "!" + (uec_number - std_uec_number);
                                    dataBase.closeConnection();
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_lecturers_names":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select lecturer_surname, lecturer_first_name, lecturer_patronymic_name from Lecturers WHERE department_name = '{arr1[0]}' ORDER BY lecturer_surname; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_lecturers_names!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + " " + reader.GetString(1) + " " + reader.GetString(2) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_lecturers_names!")
                                        message = message.Remove(message.Length - 1);
                                    message += "!" + arr[2];
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_department_general_disciplines":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select General_Disciplines.discipline_name from General_Disciplines " +
                                        $"LEFT OUTER JOIN Lecturers ON Lecturers.lecturer_surname = General_Disciplines.lecturer_surname AND Lecturers.lecturer_first_name = General_Disciplines.lecturer_first_name AND Lecturers.lecturer_patronymic_name = General_Disciplines.lecturer_patronymic_name WHERE Lecturers.department_name = '{arr1[0]}' ORDER BY General_Disciplines.discipline_name; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_department_general_disciplines!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_department_general_disciplines!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_sorted_lecturers":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select * from Lecturers WHERE department_name = '{arr1[0]}' ORDER BY lecturer_surname; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_sorted_lecturers!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetString(4) + ";" + reader.GetString(5) + ";" + reader.GetString(6) + ";" + reader.GetString(7) + ";" + reader.GetString(8) + ";" + reader.GetInt32(9) + ";" + reader.GetString(10) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_sorted_lecturers!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_count_lecturers":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select academic_degree, COUNT(*) as lecturer_count from Lecturers WHERE department_name = '{arr1[0]}' GROUP BY academic_degree; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_count_lecturers!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetInt32(1) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_count_lecturers!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_lecturers_by_degree":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select * from Lecturers WHERE department_name = '{arr1[0]}' AND academic_degree = '{arr1[1]}' ORDER BY lecturer_surname; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_lecturers_by_degree!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetString(4) + ";" + reader.GetString(5) + ";" + reader.GetString(6) + ";" + reader.GetString(7) + ";" + reader.GetString(8) + ";" + reader.GetInt32(9) + ";" + reader.GetString(10) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_lecturers_by_degree!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_lecturer_number":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select lecturer_surname, lecturer_first_name, lecturer_patronymic_name, lecturer_phone from Lecturers WHERE lecturer_surname = '{arr1[0]}' AND lecturer_first_name = '{arr1[1]}' AND lecturer_patronymic_name = '{arr1[2]}' ORDER BY lecturer_surname; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_lecturer_number!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetInt32(3) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_lecturer_number!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_lecturer_most_rearrangement_discipline":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT TOP 1 Exam_Rearrangement.general_discipline_name, COUNT(Exam_Rearrangement.general_discipline_name) AS value_occurrence FROM Exam_Rearrangement " +
                                        $"LEFT OUTER JOIN General_Disciplines ON Exam_Rearrangement.general_discipline_name = General_Disciplines.discipline_name " +
                                        $"LEFT OUTER JOIN Lecturers ON Lecturers.lecturer_surname = General_Disciplines.lecturer_surname AND Lecturers.lecturer_first_name = General_Disciplines.lecturer_first_name AND Lecturers.lecturer_patronymic_name = General_Disciplines.lecturer_patronymic_name WHERE Lecturers.department_name = '{arr1[0]}' GROUP BY Exam_Rearrangement.general_discipline_name ORDER BY value_occurrence DESC;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        message = reader.GetString(0);
                                    }
                                    reader.Close();
                                    queryString = $"SELECT lecturer_surname, lecturer_first_name, lecturer_patronymic_name, discipline_name FROM General_Disciplines where discipline_name = '{message}'; COMMIT TRANSACTION;";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    message = "give_lecturer_most_rearrangement_discipline!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_lecturer_most_rearrangement_discipline!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_lecturer_most_chosen_discipline":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT TOP 1 Disciplines_Selection.elective_discipline_cipher, COUNT(Disciplines_Selection.elective_discipline_cipher) AS value_occurrence FROM Disciplines_Selection " +
                                        $"LEFT OUTER JOIN Elective_Disciplines ON Elective_Disciplines.discipline_cipher = Disciplines_Selection.elective_discipline_cipher " +
                                        $"LEFT OUTER JOIN Lecturers ON Lecturers.lecturer_surname = Elective_Disciplines.lecturer_surname AND Lecturers.lecturer_first_name = Elective_Disciplines.lecturer_first_name AND Lecturers.lecturer_patronymic_name = Elective_Disciplines.lecturer_patronymic_name WHERE Lecturers.department_name = '{arr1[0]}' and Disciplines_Selection.elective_discipline_cipher != '' GROUP BY Disciplines_Selection.elective_discipline_cipher ORDER BY value_occurrence DESC;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        message = reader.GetString(0);
                                    }
                                    reader.Close();
                                    queryString = $"SELECT lecturer_surname, lecturer_first_name, lecturer_patronymic_name, discipline_name FROM Elective_Disciplines where discipline_cipher = '{message}'; COMMIT TRANSACTION;";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    message = "give_lecturer_most_chosen_discipline!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_lecturer_most_chosen_discipline!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_lecturer_by_discipline":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select Lecturers.* from General_Disciplines " +
                                        $"LEFT OUTER JOIN Lecturers ON Lecturers.lecturer_surname = General_Disciplines.lecturer_surname AND Lecturers.lecturer_first_name = General_Disciplines.lecturer_first_name AND Lecturers.lecturer_patronymic_name = General_Disciplines.lecturer_patronymic_name WHERE General_Disciplines.discipline_name = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_lecturer_by_discipline!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetString(4) + ";" + reader.GetString(5) + ";" + reader.GetString(6) + ";" + reader.GetString(7) + ";" + reader.GetString(8) + ";" + reader.GetInt32(9) + ";" + reader.GetString(10) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_lecturer_by_discipline!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_sorted_generale_disciplines":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select General_Disciplines.* from General_Disciplines " +
                                        $"LEFT OUTER JOIN Lecturers ON Lecturers.lecturer_surname = General_Disciplines.lecturer_surname AND Lecturers.lecturer_first_name = General_Disciplines.lecturer_first_name AND Lecturers.lecturer_patronymic_name = General_Disciplines.lecturer_patronymic_name WHERE Lecturers.department_name = '{arr1[0]}' ORDER BY General_Disciplines.discipline_name; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_sorted_generale_disciplines!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetInt32(4) + ";" + reader.GetString(5) + ";" + reader.GetInt32(6) + ";" + reader.GetString(7) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_sorted_generale_disciplines!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_count_generale_disciplines_by_lecturers":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select General_Disciplines.lecturer_surname, General_Disciplines.lecturer_first_name, General_Disciplines.lecturer_patronymic_name, COUNT(*) as generale_disciplines_count from General_Disciplines " +
                                        $"LEFT OUTER JOIN Lecturers ON Lecturers.lecturer_surname = General_Disciplines.lecturer_surname AND Lecturers.lecturer_first_name = General_Disciplines.lecturer_first_name AND Lecturers.lecturer_patronymic_name = General_Disciplines.lecturer_patronymic_name WHERE Lecturers.department_name = '{arr1[0]}' GROUP BY General_Disciplines.lecturer_surname, General_Disciplines.lecturer_first_name, General_Disciplines.lecturer_patronymic_name; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_count_generale_disciplines_by_lecturers!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetInt32(3) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_count_generale_disciplines_by_lecturers!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_generale_disciplines_by_lecturer_semester":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select * from General_Disciplines WHERE lecturer_surname = '{arr1[0]}' and lecturer_first_name = '{arr1[1]}' and lecturer_patronymic_name = '{arr1[2]}' and semester = '{arr1[3]}' ORDER BY discipline_name; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_generale_disciplines_by_lecturer_semester!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetInt32(4) + ";" + reader.GetString(5) + ";" + reader.GetInt32(6) + ";" + reader.GetString(7) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_generale_disciplines_by_lecturer_semester!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_choosen_disciplines_by_department_semester":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT DISTINCT Disciplines_Selection.elective_discipline_cipher, Elective_Disciplines.discipline_name, Elective_Disciplines.lecturer_surname, Elective_Disciplines.lecturer_first_name, Elective_Disciplines.lecturer_patronymic_name, Elective_Disciplines.hours_number, Elective_Disciplines.course FROM Disciplines_Selection " +
                                        $"LEFT OUTER JOIN Elective_Disciplines ON Elective_Disciplines.discipline_cipher = Disciplines_Selection.elective_discipline_cipher " +
                                        $"LEFT OUTER JOIN Lecturers ON Lecturers.lecturer_surname = Elective_Disciplines.lecturer_surname AND Lecturers.lecturer_first_name = Elective_Disciplines.lecturer_first_name AND Lecturers.lecturer_patronymic_name = Elective_Disciplines.lecturer_patronymic_name WHERE Disciplines_Selection.semester = '{arr1[1]}' AND Lecturers.department_name = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_choosen_disciplines_by_department_semester!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetString(4) + ";" + reader.GetInt32(5) + ";" + reader.GetInt32(6) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_choosen_disciplines_by_department_semester!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_count_generale_disciplines_by_evaluation_forms":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select evaluation_form, COUNT(*) as generale_disciplines_count from General_Disciplines " +
                                        $"LEFT OUTER JOIN Lecturers ON Lecturers.lecturer_surname = General_Disciplines.lecturer_surname AND Lecturers.lecturer_first_name = General_Disciplines.lecturer_first_name AND Lecturers.lecturer_patronymic_name = General_Disciplines.lecturer_patronymic_name WHERE Lecturers.department_name = '{arr1[0]}' GROUP BY evaluation_form; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_count_generale_disciplines_by_evaluation_forms!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetInt32(1) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_count_generale_disciplines_by_evaluation_forms!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_generale_disciplines_by_evaluation_form":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select * from General_Disciplines " +
                                        $"LEFT OUTER JOIN Lecturers ON Lecturers.lecturer_surname = General_Disciplines.lecturer_surname AND Lecturers.lecturer_first_name = General_Disciplines.lecturer_first_name AND Lecturers.lecturer_patronymic_name = General_Disciplines.lecturer_patronymic_name WHERE Lecturers.department_name = '{arr1[0]}' and evaluation_form = '{arr1[1]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_generale_disciplines_by_evaluation_form!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetInt32(4) + ";" + reader.GetString(5) + ";" + reader.GetInt32(6) + ";" + reader.GetString(7) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_generale_disciplines_by_evaluation_form!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_count_students_by_education_forms":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select education_form, COUNT(*) as students_count from Students WHERE group_cipher = '{arr1[0]}' GROUP BY education_form; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_count_students_by_education_forms!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetInt32(1) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_count_students_by_education_forms!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_active_students_information":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select Students.* from Students " +
                                        $"INNER JOIN Student_Activities ON Students.student_surname = Student_Activities.student_surname AND Students.student_first_name = Student_Activities.student_first_name AND Students.student_patronymic_name = Student_Activities.student_patronymic_name WHERE group_cipher = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_active_students_information!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetString(4) + ";" + reader.GetString(5) + ";" + reader.GetString(6) + ";" + reader.GetString(7) + ";" + reader.GetString(8) + ";" + reader.GetString(9) + ";" + reader.GetString(10) + ";" + reader.GetString(11) + ";" + reader.GetString(12) + ";" + reader.GetInt32(13) + ";" + reader.GetString(14) + ";" + reader.GetString(15) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_active_students_information!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_most_active_student":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT TOP 1 student_surname, student_first_name, student_patronymic_name, COUNT(participation_code) AS value_occurrence FROM Student_Activities GROUP BY student_surname, student_first_name, student_patronymic_name ORDER BY value_occurrence DESC;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    string temp = message;
                                    while (reader.Read())
                                    {
                                        message = reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2);
                                    }
                                    reader.Close();
                                    if (message != temp)
                                    {
                                        queryString = $"SELECT * FROM Students where student_surname = '{message.Split(';')[0]}' AND student_first_name = '{message.Split(';')[1]}' AND student_patronymic_name = '{message.Split(';')[2]}'; COMMIT TRANSACTION;";
                                        command = new SqlCommand(queryString, dataBase.getConnection());
                                        reader = command.ExecuteReader();
                                        message = "give_most_active_student!";
                                        while (reader.Read())
                                        {
                                            message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetString(3) + ";" + reader.GetString(4) + ";" + reader.GetString(5) + ";" + reader.GetString(6) + ";" + reader.GetString(7) + ";" + reader.GetString(8) + ";" + reader.GetString(9) + ";" + reader.GetString(10) + ";" + reader.GetString(11) + ";" + reader.GetString(12) + ";" + reader.GetInt32(13) + ";" + reader.GetString(14) + ";" + reader.GetString(15) + "|";
                                        }
                                        reader.Close();
                                    }
                                    else
                                    {
                                        queryString = $"COMMIT TRANSACTION;";
                                        command = new SqlCommand(queryString, dataBase.getConnection());
                                        command.ExecuteNonQuery();
                                        message = "give_most_active_student!";
                                    }
                                    dataBase.closeConnection();
                                    if (message != "give_most_active_student!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_fellows":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select specialty_name from Groups where group_cipher = '{arr1[0]}';";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    string specialty_name = "";
                                    while (reader.Read())
                                    {
                                        specialty_name = reader.GetString(0);
                                    }
                                    reader.Close();
                                    queryString = $"select COUNT(*) from Rating_Table " +
                                        $"LEFT OUTER JOIN Students ON Students.student_surname = Rating_Table.student_surname AND Students.student_first_name = Rating_Table.student_first_name AND Students.student_patronymic_name = Rating_Table.student_patronymic_name " +
                                        $"LEFT OUTER JOIN Groups ON Groups.group_cipher = Students.group_cipher where Groups.specialty_name = '{specialty_name}';";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    int number = 0;
                                    while (reader.Read())
                                    {
                                        number = reader.GetInt32(0);
                                    }
                                    reader.Close();
                                    number = (int)Math.Round(Convert.ToDouble(number) * 0.4);
                                    queryString = $"select TOP {number} Rating_Table.student_surname, Rating_Table.student_first_name, Rating_Table.student_patronymic_name, Rating_Table.final_points, Rating_Table.rating_date from Rating_Table " +
                                        $"LEFT OUTER JOIN Students ON Students.student_surname = Rating_Table.student_surname AND Students.student_first_name = Rating_Table.student_first_name AND Students.student_patronymic_name = Rating_Table.student_patronymic_name " +
                                        $"LEFT OUTER JOIN Groups ON Groups.group_cipher = Students.group_cipher where Groups.specialty_name = '{specialty_name}' and not exists (select Exam_Rearrangement.student_surname, Exam_Rearrangement.student_first_name, Exam_Rearrangement.student_patronymic_name from Exam_Rearrangement where Exam_Rearrangement.student_surname = Rating_Table.student_surname and Exam_Rearrangement.student_first_name = Rating_Table.student_first_name and Exam_Rearrangement.student_patronymic_name = Rating_Table.student_patronymic_name) ORDER BY Rating_Table.final_points DESC; COMMIT TRANSACTION;";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    message = "give_fellows!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetFloat(3) + ";" + reader.GetDateTime(4) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_fellows!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_advanced_fellows":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select specialty_name from Groups where group_cipher = '{arr1[0]}';";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    string specialty_name = "";
                                    while (reader.Read())
                                    {
                                        specialty_name = reader.GetString(0);
                                    }
                                    reader.Close();
                                    queryString = $"select COUNT(*) from Rating_Table " +
                                        $"LEFT OUTER JOIN Students ON Students.student_surname = Rating_Table.student_surname AND Students.student_first_name = Rating_Table.student_first_name AND Students.student_patronymic_name = Rating_Table.student_patronymic_name " +
                                        $"LEFT OUTER JOIN Groups ON Groups.group_cipher = Students.group_cipher where Groups.specialty_name = '{specialty_name}';";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    int number = 0;
                                    while (reader.Read())
                                    {
                                        number = reader.GetInt32(0);
                                    }
                                    reader.Close();
                                    number = (int)Math.Round(Convert.ToDouble(number) * 0.4);
                                    queryString = $"select TOP {number} Rating_Table.student_surname, Rating_Table.student_first_name, Rating_Table.student_patronymic_name, Rating_Table.final_points, Rating_Table.rating_date from Rating_Table " +
                                        $"LEFT OUTER JOIN Students ON Students.student_surname = Rating_Table.student_surname AND Students.student_first_name = Rating_Table.student_first_name AND Students.student_patronymic_name = Rating_Table.student_patronymic_name " +
                                        $"LEFT OUTER JOIN Groups ON Groups.group_cipher = Students.group_cipher where Groups.specialty_name = '{specialty_name}' and not exists (select Exam_Results.exam_code from Exam_Results where Exam_Results.points < 90 and Rating_Table.student_surname = Exam_Results.student_surname and Rating_Table.student_first_name = Exam_Results.student_first_name and Rating_Table.student_patronymic_name = Exam_Results.student_patronymic_name) and not exists (select Assessments_Results.assessment_code from Assessments_Results where Assessments_Results.points < 90 and Rating_Table.student_surname = Assessments_Results.student_surname and Rating_Table.student_first_name = Assessments_Results.student_first_name and Rating_Table.student_patronymic_name = Assessments_Results.student_patronymic_name) ORDER BY Rating_Table.final_points DESC; COMMIT TRANSACTION;";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    message = "give_advanced_fellows!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + ";" + reader.GetString(1) + ";" + reader.GetString(2) + ";" + reader.GetFloat(3) + ";" + reader.GetDateTime(4) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_advanced_fellows!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_scholarship_amount":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select specialty_name from Groups where group_cipher = '{arr1[0]}';";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    string specialty_name = "";
                                    while (reader.Read())
                                    {
                                        specialty_name = reader.GetString(0);
                                    }
                                    reader.Close();
                                    queryString = $"select COUNT(*) from Rating_Table " +
                                        $"LEFT OUTER JOIN Students ON Students.student_surname = Rating_Table.student_surname AND Students.student_first_name = Rating_Table.student_first_name AND Students.student_patronymic_name = Rating_Table.student_patronymic_name " +
                                        $"LEFT OUTER JOIN Groups ON Groups.group_cipher = Students.group_cipher where Groups.specialty_name = '{specialty_name}';";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    int number = 0;
                                    while (reader.Read())
                                    {
                                        number = reader.GetInt32(0);
                                    }
                                    reader.Close();
                                    number = (int)Math.Round(Convert.ToDouble(number) * 0.4);
                                    queryString = $"select TOP {number} Rating_Table.student_surname, Rating_Table.student_first_name, Rating_Table.student_patronymic_name, Rating_Table.final_points, Rating_Table.rating_date from Rating_Table " +
                                        $"LEFT OUTER JOIN Students ON Students.student_surname = Rating_Table.student_surname AND Students.student_first_name = Rating_Table.student_first_name AND Students.student_patronymic_name = Rating_Table.student_patronymic_name " +
                                        $"LEFT OUTER JOIN Groups ON Groups.group_cipher = Students.group_cipher where Groups.specialty_name = '{specialty_name}' and not exists (select Exam_Rearrangement.student_surname, Exam_Rearrangement.student_first_name, Exam_Rearrangement.student_patronymic_name from Exam_Rearrangement where Exam_Rearrangement.student_surname = Rating_Table.student_surname and Exam_Rearrangement.student_first_name = Rating_Table.student_first_name and Exam_Rearrangement.student_patronymic_name = Rating_Table.student_patronymic_name) ORDER BY Rating_Table.final_points DESC;";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    int sum = 0;
                                    while (reader.Read())
                                    {
                                        sum += 2000;
                                    }
                                    reader.Close();
                                    queryString = $"select TOP {number} Rating_Table.student_surname, Rating_Table.student_first_name, Rating_Table.student_patronymic_name, Rating_Table.final_points, Rating_Table.rating_date from Rating_Table " +
                                        $"LEFT OUTER JOIN Students ON Students.student_surname = Rating_Table.student_surname AND Students.student_first_name = Rating_Table.student_first_name AND Students.student_patronymic_name = Rating_Table.student_patronymic_name " +
                                        $"LEFT OUTER JOIN Groups ON Groups.group_cipher = Students.group_cipher where Groups.specialty_name = '{specialty_name}' and not exists (select Exam_Results.exam_code from Exam_Results where Exam_Results.points < 90 and Rating_Table.student_surname = Exam_Results.student_surname and Rating_Table.student_first_name = Exam_Results.student_first_name and Rating_Table.student_patronymic_name = Exam_Results.student_patronymic_name) and not exists (select Assessments_Results.assessment_code from Assessments_Results where Assessments_Results.points < 90 and Rating_Table.student_surname = Assessments_Results.student_surname and Rating_Table.student_first_name = Assessments_Results.student_first_name and Rating_Table.student_patronymic_name = Assessments_Results.student_patronymic_name) ORDER BY Rating_Table.final_points DESC; COMMIT TRANSACTION;";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        sum += 1000;
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    message = "give_scholarship_amount!" + specialty_name + ";" + sum;
                                    if (message != "give_scholarship_amount!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "start_elections":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; DELETE FROM Disciplines_Selection; " +
                                        $"UPDATE Elective_Disciplines SET status = 'available', students_number = 0; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    command.ExecuteNonQuery();
                                    dataBase.closeConnection();
                                    message = "elections_are_going!";
                                    server.BroadcastMessageToAll(message, this.Id);
                                    break;
                                }

                            case "start_reelections":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; UPDATE Elective_Disciplines SET status = 'inaccessible' WHERE students_number < 7 AND students_number >= 50; " +
                                        $"DELETE FROM Disciplines_Selection WHERE elective_discipline_cipher IN (SELECT discipline_cipher FROM Elective_Disciplines WHERE status = 'inaccessible'); COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    command.ExecuteNonQuery();
                                    dataBase.closeConnection();
                                    message = "reelections_are_going!";
                                    server.BroadcastMessageToAll(message, this.Id);
                                    break;
                                }

                            case "end_elections":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; UPDATE Elective_Disciplines SET status = 'inaccessible' WHERE students_number < 7 AND students_number >= 50; " +
                                        $"DELETE FROM Disciplines_Selection WHERE elective_discipline_cipher IN (SELECT discipline_cipher FROM Elective_Disciplines WHERE status = 'inaccessible'); " +
                                        $"UPDATE Disciplines_Selection SET status = 'accepted'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    command.ExecuteNonQuery();
                                    dataBase.closeConnection();
                                    message = "elections_are_over!";
                                    server.BroadcastMessageToAll(message, this.Id);
                                    break;
                                }

                            case "choose_discipline":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select students_number from Elective_Disciplines where discipline_cipher = '{arr1[3]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    int students_number = 0;
                                    while (reader.Read())
                                    {
                                        students_number = reader.GetInt32(0);
                                    }
                                    reader.Close();
                                    if (students_number < 50)
                                    {
                                        queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select COUNT(*) from Disciplines_Selection where student_surname = '{arr1[0]}' and student_first_name = '{arr1[1]}' and student_patronymic_name = '{arr1[2]}' and elective_discipline_cipher = '{arr1[3]}'; COMMIT TRANSACTION;";
                                        command = new SqlCommand(queryString, dataBase.getConnection());
                                        reader = command.ExecuteReader();
                                        int number = 0;
                                        while (reader.Read())
                                        {
                                            number = reader.GetInt32(0);
                                        }
                                        reader.Close();
                                        if (number == 0)
                                        {
                                            queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select Groups.fec_amount, Groups.uec_amount from Groups " +
                                                    $"LEFT OUTER JOIN Students ON Students.group_cipher = Groups.group_cipher where Students.student_surname = '{arr1[0]}' and Students.student_first_name = '{arr1[1]}' and Students.student_patronymic_name = '{arr1[2]}'; COMMIT TRANSACTION;";
                                            command = new SqlCommand(queryString, dataBase.getConnection());
                                            reader = command.ExecuteReader();
                                            int fec_number = 0;
                                            int uec_number = 0;
                                            while (reader.Read())
                                            {
                                                fec_number = reader.GetInt32(0);
                                                uec_number = reader.GetInt32(1);
                                            }
                                            reader.Close();

                                            queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select COUNT(*) from Disciplines_Selection where student_surname = '{arr1[0]}' and student_first_name = '{arr1[1]}' and student_patronymic_name = '{arr1[2]}' and kind = '{arr1[6]}'; COMMIT TRANSACTION;";
                                            command = new SqlCommand(queryString, dataBase.getConnection());
                                            reader = command.ExecuteReader();
                                            int ec_number = 0;
                                            while (reader.Read())
                                            {
                                                ec_number = reader.GetInt32(0);
                                            }
                                            reader.Close();
                                            if ((arr1[6] == "ФВК" && fec_number > ec_number) || (arr1[6] == "УВК" && uec_number > ec_number))
                                            {
                                                queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; INSERT INTO Disciplines_Selection (student_surname, student_first_name, student_patronymic_name, elective_discipline_cipher, semester, status, kind) VALUES ('{arr1[0]}', '{arr1[1]}', '{arr1[2]}', '{arr1[3]}', {Convert.ToInt32(arr1[4])}, '{arr1[5]}', '{arr1[6]}'); " +
                                                $"UPDATE Elective_Disciplines SET students_number = {students_number + 1} where discipline_cipher = '{arr1[3]}'; COMMIT TRANSACTION;";
                                                command = new SqlCommand(queryString, dataBase.getConnection());
                                                command.ExecuteNonQuery();
                                                message = $"success_choosing_discipline!{arr1[6]};{arr1[3]};{arr1[4]}!successfully";
                                            }
                                            else
                                            {
                                                message = $"success_choosing_discipline!{arr1[6]};{arr1[3]};{arr1[4]}!failed1";
                                            }
                                        }
                                        else
                                        {
                                            message = $"success_choosing_discipline!{arr1[6]};{arr1[3]};{arr1[4]}!failed2";
                                        }
                                    }
                                    else
                                    {
                                        message = $"success_choosing_discipline!{arr1[6]};{arr1[3]};{arr1[4]}!failed";
                                    }
                                    dataBase.closeConnection();
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "evaluate_assessments":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string result = "";
                                    if (Convert.ToInt32(arr1[4]) >= 60)
                                    {
                                        result = "залік";
                                    }
                                    else
                                    {
                                        result = "незалік";
                                    }
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT COUNT(*) FROM Assessments_Results WHERE student_surname = '{arr1[0]}' AND student_first_name = '{arr1[1]}' AND student_patronymic_name = '{arr1[2]}' AND general_discipline_name = '{arr1[3]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    int students_number = 0;
                                    while (reader.Read())
                                    {
                                        students_number = reader.GetInt32(0);
                                    }
                                    reader.Close();
                                    if (students_number == 0)
                                    {
                                        queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; INSERT INTO Assessments_Results (student_surname, student_first_name, student_patronymic_name, general_discipline_name, points, result, assessments_date) VALUES ('{arr1[0]}', '{arr1[1]}', '{arr1[2]}', '{arr1[3]}', '{Convert.ToInt32(arr1[4])}', '{result}', GETDATE()); COMMIT TRANSACTION;";
                                        command = new SqlCommand(queryString, dataBase.getConnection());
                                        command.ExecuteNonQuery();
                                        message = $"success_evaluate_assessments!{arr1[0]};{arr1[1]};{arr1[2]};{arr1[3]}!successfully";
                                    }
                                    else
                                    {
                                        message = $"success_evaluate_assessments!{arr1[0]};{arr1[1]};{arr1[2]};{arr1[3]}!failed";
                                    }
                                    dataBase.closeConnection();
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "evaluate_student_activities":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT COUNT(*) FROM Student_Activities " +
                                        $"LEFT OUTER JOIN University_Activities ON University_Activities.activity_code = Student_Activities.activity_code WHERE University_Activities.activity_name = '{arr1[3]}' AND Student_Activities.student_surname = '{arr1[0]}' AND Student_Activities.student_first_name = '{arr1[1]}' AND Student_Activities.student_patronymic_name = '{arr1[2]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    int students_number = 0;
                                    while (reader.Read())
                                    {
                                        students_number = reader.GetInt32(0);
                                    }
                                    reader.Close();
                                    if (students_number == 0)
                                    {
                                        queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT activity_code FROM University_Activities WHERE activity_name = '{arr1[3]}'; COMMIT TRANSACTION;";
                                        command = new SqlCommand(queryString, dataBase.getConnection());
                                        dataBase.openConnection();
                                        reader = command.ExecuteReader();
                                        string name = "";
                                        while (reader.Read())
                                        {
                                            name = reader.GetString(0);
                                        }
                                        reader.Close();

                                        queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; INSERT INTO Student_Activities (student_surname, student_first_name, student_patronymic_name, activity_code, participation_date) VALUES ('{arr1[0]}', '{arr1[1]}', '{arr1[2]}', '{name}', GETDATE()); COMMIT TRANSACTION;";
                                        command = new SqlCommand(queryString, dataBase.getConnection());
                                        command.ExecuteNonQuery();
                                        message = $"success_evaluate_student_activities!{arr1[0]};{arr1[1]};{arr1[2]};{arr1[3]}!successfully";
                                    }
                                    else
                                    {
                                        message = $"success_evaluate_student_activities!{arr1[0]};{arr1[1]};{arr1[2]};{arr1[3]}!failed";
                                    }
                                    dataBase.closeConnection();
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "evaluate_elective_assessments":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string result = "";
                                    if (Convert.ToInt32(arr1[4]) >= 60)
                                    {
                                        result = "залік";
                                    }
                                    else
                                    {
                                        result = "незалік";
                                    }
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT COUNT(*) FROM Assessments_Results " +
                                        $"LEFT OUTER JOIN Elective_Disciplines ON Elective_Disciplines.discipline_cipher = Assessments_Results.elective_discipline_cipher WHERE Assessments_Results.student_surname = '{arr1[0]}' AND Assessments_Results.student_first_name = '{arr1[1]}' AND Assessments_Results.student_patronymic_name = '{arr1[2]}' AND Elective_Disciplines.discipline_name = '{arr1[3]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    int students_number = 0;
                                    while (reader.Read())
                                    {
                                        students_number = reader.GetInt32(0);
                                    }
                                    reader.Close();
                                    if (students_number == 0)
                                    {
                                        queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT discipline_cipher FROM Elective_Disciplines WHERE discipline_name = '{arr1[3]}'; COMMIT TRANSACTION;";
                                        command = new SqlCommand(queryString, dataBase.getConnection());
                                        dataBase.openConnection();
                                        reader = command.ExecuteReader();
                                        string name = "";
                                        while (reader.Read())
                                        {
                                            name = reader.GetString(0);
                                        }
                                        reader.Close();

                                        queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; INSERT INTO Assessments_Results (student_surname, student_first_name, student_patronymic_name, elective_discipline_cipher, result, assessments_date) VALUES ('{arr1[0]}', '{arr1[1]}', '{arr1[2]}', '{name}', '{Convert.ToInt32(arr1[4])}', '{result}', GETDATE()); COMMIT TRANSACTION;";
                                        command = new SqlCommand(queryString, dataBase.getConnection());
                                        command.ExecuteNonQuery();
                                        message = $"success_evaluate_assessments!{arr1[0]};{arr1[1]};{arr1[2]};{arr1[3]}!successfully";
                                    }
                                    else
                                    {
                                        message = $"success_evaluate_assessments!{arr1[0]};{arr1[1]};{arr1[2]};{arr1[3]}!failed";
                                    }
                                    dataBase.closeConnection();
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "evaluate_exam":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string result = "";
                                    if (Convert.ToInt32(arr1[4]) >= 60)
                                    {
                                        result = "залік";
                                    }
                                    else
                                    {
                                        result = "перескладання";
                                    }
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT COUNT(*) FROM Exam_Results WHERE student_surname = '{arr1[0]}' AND student_first_name = '{arr1[1]}' AND student_patronymic_name = '{arr1[2]}' AND general_discipline_name = '{arr1[3]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    int students_number = 0;
                                    while (reader.Read())
                                    {
                                        students_number = reader.GetInt32(0);
                                    }
                                    reader.Close();
                                    if (students_number == 0)
                                    {
                                        queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; INSERT INTO Exam_Results (student_surname, student_first_name, student_patronymic_name, general_discipline_name, points, exam_date, rearrangement) VALUES ('{arr1[0]}', '{arr1[1]}', '{arr1[2]}', '{arr1[3]}', '{Convert.ToInt32(arr1[4])}', GETDATE(), '{result}'); COMMIT TRANSACTION;";
                                        command = new SqlCommand(queryString, dataBase.getConnection());
                                        command.ExecuteNonQuery();
                                        message = $"success_evaluate_exam!{arr1[0]};{arr1[1]};{arr1[2]};{arr1[3]}!successfully";
                                    }
                                    else
                                    {
                                        queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT COUNT(*) FROM Exam_Rearrangement WHERE student_surname = '{arr1[0]}' AND student_first_name = '{arr1[1]}' AND student_patronymic_name = '{arr1[2]}' AND general_discipline_name = '{arr1[3]}'; COMMIT TRANSACTION;";
                                        command = new SqlCommand(queryString, dataBase.getConnection());
                                        dataBase.openConnection();
                                        reader = command.ExecuteReader();
                                        students_number = 0;
                                        while (reader.Read())
                                        {
                                            students_number = reader.GetInt32(0);
                                        }
                                        reader.Close();
                                        if (students_number == 0)
                                        {
                                            queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; INSERT INTO Exam_Rearrangement (student_surname, student_first_name, student_patronymic_name, general_discipline_name, points, rearrangement_exam_date) VALUES ('{arr1[0]}', '{arr1[1]}', '{arr1[2]}', '{arr1[3]}', '{Convert.ToInt32(arr1[4])}', GETDATE()); COMMIT TRANSACTION;";
                                            command = new SqlCommand(queryString, dataBase.getConnection());
                                            command.ExecuteNonQuery();
                                            message = $"success_evaluate_exam!{arr1[0]};{arr1[1]};{arr1[2]};{arr1[3]}!successfully_rearrangement";
                                        }
                                        else
                                        {
                                            message = $"success_evaluate_exam!{arr1[0]};{arr1[1]};{arr1[2]};{arr1[3]}!failed";
                                        }
                                    }
                                    dataBase.closeConnection();
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "calculate_rating":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select COUNT(*) from Rating_Table where student_surname = '{arr1[0]}' and student_first_name = '{arr1[1]}' and student_patronymic_name = '{arr1[2]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    int count = 0;
                                    while (reader.Read())
                                    {
                                        count = reader.GetInt32(0);
                                    }
                                    reader.Close();
                                    if (count > 0)
                                    {
                                        queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select points from Exam_Results where rearrangement = '' and student_surname = '{arr1[0]}' and student_first_name = '{arr1[1]}' and student_patronymic_name = '{arr1[2]}'; COMMIT TRANSACTION;";
                                        command = new SqlCommand(queryString, dataBase.getConnection());
                                        reader = command.ExecuteReader();
                                        double rating = 0;
                                        int number = 0;
                                        while (reader.Read())
                                        {
                                            rating += reader.GetDouble(0);
                                            number++;
                                        }
                                        reader.Close();

                                        queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select points from Exam_Rearrangement where student_surname = '{arr1[0]}' and student_first_name = '{arr1[1]}' and student_patronymic_name = '{arr1[2]}'; COMMIT TRANSACTION;";
                                        command = new SqlCommand(queryString, dataBase.getConnection());
                                        reader = command.ExecuteReader();
                                        while (reader.Read())
                                        {
                                            rating += reader.GetDouble(0);
                                            number++;
                                        }
                                        reader.Close();

                                        queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select points from Assessments_Results where student_surname = '{arr1[0]}' and student_first_name = '{arr1[1]}' and student_patronymic_name = '{arr1[2]}'; COMMIT TRANSACTION;";
                                        command = new SqlCommand(queryString, dataBase.getConnection());
                                        reader = command.ExecuteReader();
                                        while (reader.Read())
                                        {
                                            rating += reader.GetDouble(0);
                                            number++;
                                        }
                                        reader.Close();

                                        queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; SELECT University_Activities.additional_points FROM Student_Activities " +
                                            $"LEFT OUTER JOIN University_Activities ON Student_Activities.activity_code = University_Activities.activity_code where student_surname = '{arr1[0]}' and student_first_name = '{arr1[1]}' and student_patronymic_name = '{arr1[2]}'; COMMIT TRANSACTION;";
                                        command = new SqlCommand(queryString, dataBase.getConnection());
                                        reader = command.ExecuteReader();
                                        while (reader.Read())
                                        {
                                            rating += reader.GetDouble(0) / 10.0;
                                        }
                                        reader.Close();

                                        if (number != 0)
                                            rating = rating / Convert.ToDouble(number);
                                        else
                                            rating = 0;
                                        if (rating > 100)
                                            rating = 100.0;
                                        rating = Math.Round(rating, 4);

                                        queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; insert into Rating_Table (student_surname, student_first_name, student_patronymic_name, final_points, rating_date) values ('{arr1[0]}','{arr1[1]}','{arr1[2]}', '{Convert.ToString(rating).Replace(',', '.')}', GETDATE()); COMMIT TRANSACTION;";
                                        command = new SqlCommand(queryString, dataBase.getConnection());
                                        command.ExecuteNonQuery();

                                        message = $"success_calculate_rating!{arr1[0]};{arr1[1]};{arr1[2]}!successfully";
                                    }
                                    else
                                    {
                                        message = $"success_calculate_rating!{arr1[0]};{arr1[1]};{arr1[2]}!failed";
                                    }


                                    dataBase.closeConnection();
                                    message = "elections_are_going!";
                                    server.BroadcastMessageToAll(message, this.Id);
                                    break;
                                }

                            case "get_lecturer_info":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select * from Lecturers WHERE lecturer_surname = '{arr1[0]}' and lecturer_first_name = '{arr1[1]}' and lecturer_patronymic_name = '{arr1[2]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_lecturer_info!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(3) + ";" + reader.GetInt32(9) + ";" + reader.GetString(10) + ";" + reader.GetString(5) + ";" + reader.GetString(6) + ";" + reader.GetString(7) + ";" + reader.GetString(8) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_lecturer_info!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_generale_disciplines_info":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select * from General_Disciplines WHERE discipline_name = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_generale_disciplines_info!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(1) + " " + reader.GetString(2) + " " + reader.GetString(3) + ";" + reader.GetInt32(4) + ";" + reader.GetString(7) + ";" + reader.GetString(5) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_generale_disciplines_info!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_department_elective_disciplines_names":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select Elective_Disciplines.discipline_cipher from Elective_Disciplines " +
                                        $"LEFT OUTER JOIN Lecturers ON Lecturers.lecturer_surname = Elective_Disciplines.lecturer_surname AND Lecturers.lecturer_first_name = Elective_Disciplines.lecturer_first_name AND Lecturers.lecturer_patronymic_name = Elective_Disciplines.lecturer_patronymic_name WHERE Lecturers.department_name = '{arr1[0]}' ORDER BY Elective_Disciplines.discipline_cipher; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_department_elective_disciplines_names!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + "|";
                                    }
                                    reader.Close();

                                    if (message != "give_department_elective_disciplines_names!")
                                        message = message.Remove(message.Length - 1);
                                    message += "!";
                                    string temp = message;

                                    queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select lecturer_surname, lecturer_first_name, lecturer_patronymic_name from Lecturers WHERE department_name = '{arr1[0]}' ORDER BY lecturer_surname; COMMIT TRANSACTION;";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + " " + reader.GetString(1) + " " + reader.GetString(2) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != temp)
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_generale_disciplines_names":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select General_Disciplines.discipline_name from General_Disciplines " +
                                        $"LEFT OUTER JOIN Lecturers ON Lecturers.lecturer_surname = General_Disciplines.lecturer_surname AND Lecturers.lecturer_first_name = General_Disciplines.lecturer_first_name AND Lecturers.lecturer_patronymic_name = General_Disciplines.lecturer_patronymic_name WHERE Lecturers.department_name = '{arr1[0]}' ORDER BY General_Disciplines.discipline_name; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_generale_disciplines_names!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + "|";
                                    }
                                    reader.Close();

                                    if (message != "give_generale_disciplines_names!")
                                        message = message.Remove(message.Length - 1);
                                    message += "!";
                                    string temp = message;

                                    queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select lecturer_surname, lecturer_first_name, lecturer_patronymic_name from Lecturers WHERE department_name = '{arr1[0]}' ORDER BY lecturer_surname; COMMIT TRANSACTION;";
                                    command = new SqlCommand(queryString, dataBase.getConnection());
                                    reader = command.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(0) + " " + reader.GetString(1) + " " + reader.GetString(2) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != temp)
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_elective_disciplines_info":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select * from Elective_Disciplines WHERE discipline_cipher = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_elective_disciplines_info!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(1) + ";" + reader.GetString(2) + " " + reader.GetString(3) + " " + reader.GetString(4) + ";" + reader.GetInt32(5) + ";" + reader.GetString(6) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_elective_disciplines_info!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "get_student_info":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; select * from Students WHERE student_surname = '{arr1[0]}' and student_first_name = '{arr1[1]}' and student_patronymic_name = '{arr1[2]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    SqlDataReader reader = command.ExecuteReader();
                                    message = "give_student_info!";
                                    while (reader.Read())
                                    {
                                        message += reader.GetString(3) + ";" + reader.GetInt32(13) + ";" + reader.GetString(14) + ";" + reader.GetString(9) + ";" + reader.GetString(10) + ";" + reader.GetString(11) + ";" + reader.GetString(12) + "|";
                                    }
                                    reader.Close();
                                    dataBase.closeConnection();
                                    if (message != "give_student_info!")
                                        message = message.Remove(message.Length - 1);
                                    server.BroadcastMessageToOne(message, this.Id);
                                    break;
                                }

                            case "update_lecturer":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; UPDATE Lecturers SET academic_degree = '{arr1[3]}', lecturer_phone = '{arr1[4]}', lecturer_email = '{arr1[5]}', lecturer_street = '{arr1[6]}', lecturer_house = '{arr1[7]}', lecturer_city = '{arr1[8]}', lecturer_country = '{arr1[9]}' WHERE lecturer_surname = '{arr1[0]}' AND lecturer_first_name = '{arr1[1]}' AND lecturer_patronymic_name = '{arr1[2]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    command.ExecuteNonQuery();
                                    dataBase.closeConnection();
                                    break;
                                }

                            case "update_general_discipline":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; UPDATE General_Disciplines SET lecturer_surname = '{arr1[1]}', lecturer_first_name = '{arr1[2]}', lecturer_patronymic_name = '{arr1[3]}', hours_number = '{arr1[4]}', evaluation_form = '{arr1[5]}', semester = '{arr1[6]}' WHERE discipline_name = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    command.ExecuteNonQuery();
                                    dataBase.closeConnection();
                                    break;
                                }

                            case "update_elective_discipline":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; UPDATE Elective_Disciplines SET lecturer_surname = '{arr1[1]}', lecturer_first_name = '{arr1[2]}', lecturer_patronymic_name = '{arr1[3]}', hours_number = '{arr1[4]}', semester = '{arr1[5]}' WHERE discipline_cipher = '{arr1[0]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    command.ExecuteNonQuery();
                                    dataBase.closeConnection();
                                    break;
                                }

                            case "update_student":
                                {
                                    string[] arr1 = arr[1].Split(new char[] { ';' });
                                    string queryString = $"SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; BEGIN TRANSACTION; UPDATE Students SET group_cipher = '{arr1[3]}', student_phone = '{arr1[4]}', student_email = '{arr1[5]}', student_current_street = '{arr1[6]}', student_current_house = '{arr1[7]}', student_current_city = '{arr1[8]}', student_current_country = '{arr1[9]}' WHERE student_surname = '{arr1[0]}' AND student_first_name = '{arr1[1]}' AND student_patronymic_name = '{arr1[2]}'; COMMIT TRANSACTION;";
                                    SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());
                                    dataBase.openConnection();
                                    command.ExecuteNonQuery();
                                    dataBase.closeConnection();
                                    break;
                                }
                        }
                        Thread.Sleep(500);
                        //server.ContinueMessage(this.Id);
                    }
                    catch (Exception e)
                    {
                        break;
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
            finally
            {
                // в случае выхода из цикла закрываем ресурсы
                server.RemoveConnection(this.Id);
                Close();
            }
        }

        // чтение входящего сообщения и преобразование в строку
        private string GetMessage()
        {
            byte[] data = new byte[64]; // буфер для получаемых данных
            StringBuilder builder = new StringBuilder();
            int bytes = 0;
            do
            {
                bytes = Stream.Read(data, 0, data.Length);
                builder.Append(Encoding.Unicode.GetString(data, 0, bytes));
            }
            while (Stream.DataAvailable);

            return builder.ToString();
        }
        // закрытие подключения
        protected internal void Close()
        {
            if (Stream != null)
                Stream.Close();
            if (client != null)
                client.Close();
        }
    }
}

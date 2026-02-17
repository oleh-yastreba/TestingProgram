using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using ModelsLibrary.Models;
using System.Windows.Controls;
using static System.Net.Mime.MediaTypeNames;
using Server.Repositories.Implementations;
using Server.Repositories.Interfaces;

namespace Server.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        #region PROPERTIES
        public int PortField { get; set; } = 9001;
        public string AddressField { get; set; } = "127.0.0.1";


        private TextBox _logField;
        public TextBox LogField
        {
            get { return _logField; }
            set
            {
                _logField = value;
                NotifyPropertyChanged("LogField");
            }
        }


        IPAddress addr;
        IPEndPoint ep;

        TcpListener listener;
        Thread listeberThread;
        BinaryFormatter bf = new BinaryFormatter();

        UsersRepository _usersRepository = new UsersRepository();
        TestRepository _testRepository = new TestRepository();
        QuestionRepository _questionRepository = new QuestionRepository();
        AnswerRepository _answerRepository = new AnswerRepository();
        PassedAnswerRepository _passedAnswerRepository = new PassedAnswerRepository();
        PassedQuestionRepository _passedQuestionRepository = new PassedQuestionRepository();
        PassedTestRepository _passedTestRepository = new PassedTestRepository();
        #endregion

        public void StartServer()
        {
            addr = IPAddress.Parse(AddressField);

            ep = new IPEndPoint(addr, PortField);
            listener = new TcpListener(ep);
            listener.Start();

            listeberThread = new Thread(new ThreadStart(WorkMethod));
            listeberThread.IsBackground = true;
            listeberThread.Start();

        }

        private void WorkMethod()
        {
            bool isFirstServerRun = true;
            try
            {
                while (true)
                {
                    if (isFirstServerRun)
                    {
                        LogField.Dispatcher.Invoke(new Action(() =>
                        {
                            LogField.Text += DateTime.Now + $" -> Server has started\r\n";
                        }));
                        isFirstServerRun = false;
                    }

                    // 1
                    TcpClient acceptor = listener.AcceptTcpClient();
                    NetworkStream ns = acceptor.GetStream();
                    MyRequest request = (MyRequest)bf.Deserialize(ns);

                    // 2
                    switch (request.Header)
                    {
                        // * - User
                        case "AUTH":
                            //Обробка запиту на авторизацію
                            User user = request.AuthUser;
                            string login = user.Login;
                            string passw = user.Password;

                            string userRole = "";

                            // 1
                            // -> Далі - перевірка пари (логін/пароль) у базі даних ...
                            //--------------------
                            string message = "";

                            user = _usersRepository.ValidateUser(login, passw);

                            if (user != null)
                                message = "SUCCESS";
                            else
                                message = "FAILED";

                            if (_usersRepository.IsAdmin(login, passw))
                                userRole = "admin";
                            if (_usersRepository.IsUser(login, passw))
                                userRole = "user";

                            // 2
                            MyResponse response = new MyResponse()
                            {
                                Message = message,
                                UserRole = userRole,
                                CurrentUser = user
                            };
                            bf.Serialize(ns, response);

                            // 3
                            LogField.Dispatcher.Invoke(new Action(() =>
                            {
                                LogField.Text += DateTime.Now + $" -> Authorization request: {login}/{passw} => {message}\r\n";
                            }));
                            break;

                        case "GET_ALL_USERS":
                            user = request.AuthUser;
                            login = user.Login;
                            passw = user.Password;

                            // 1
                            List<User> AllUsers = _usersRepository.GetAllUsers();

                            // 2
                            response = new MyResponse()
                            {
                                Users = AllUsers
                            };
                            bf.Serialize(ns, response);

                            // 3
                            LogField.Dispatcher.Invoke(new Action(() =>
                            {
                                LogField.Text += DateTime.Now + $" -> Get all Users request: {login}\r\n";
                            }));
                            break;

                        // * - Test
                        case "GET_ALL_TESTS":
                            user = request.AuthUser;
                            login = user.Login;
                            passw = user.Password;

                            // 1
                            List<Test> AllTests = _testRepository.GetAllTests();

                            // 2
                            response = new MyResponse()
                            {
                                Tests = AllTests
                            };
                            bf.Serialize(ns, response);

                            // 3
                            LogField.Dispatcher.Invoke(new Action(() =>
                            {
                                LogField.Text += DateTime.Now + $" -> Get all Tests request: {login}\r\n";
                            }));
                            break;

                        case "ADD_TEST":
                            user = request.AuthUser;
                            login = user.Login;
                            passw = user.Password;

                            // 1
                            Test newTest = request.NewTest;
                            _testRepository.AddTest(newTest);
                            message = "SUCCESS";

                            // 2
                            response = new MyResponse()
                            {
                                Message = message
                            };
                            bf.Serialize(ns, response);

                            // 3
                            LogField.Dispatcher.Invoke(new Action(() =>
                            {
                                LogField.Text += DateTime.Now + $" -> Add new Test request: {login}\r\n";
                            }));
                            break;

                        case "DEL_TEST":
                            user = request.AuthUser;
                            login = user.Login;
                            passw = user.Password;

                            // 1
                            int delTestId = request.DelTestId;
                            _testRepository.DelTest(delTestId);
                            message = "SUCCESS";

                            // 2
                            response = new MyResponse()
                            {
                                Message = message
                            };
                            bf.Serialize(ns, response);

                            // 3
                            LogField.Dispatcher.Invoke(new Action(() =>
                            {
                                LogField.Text += DateTime.Now + $" -> Del Test request: {login}\r\n";
                            }));
                            break;

                        case "EDIT_TEST":
                            user = request.AuthUser;
                            login = user.Login;
                            passw = user.Password;

                            // 1
                            Test editTest = request.EditTest;
                            _testRepository.UpdateTest(editTest);
                            message = "SUCCESS";

                            // 2
                            response = new MyResponse()
                            {
                                Message = message
                            };
                            bf.Serialize(ns, response);

                            // 3
                            LogField.Dispatcher.Invoke(new Action(() =>
                            {
                                LogField.Text += DateTime.Now + $" -> Edit Test request: {login}\r\n";
                            }));
                            break;

                        case "GET_ALL_AVAILABLE_TESTS":
                            user = request.AuthUser;
                            login = user.Login;
                            passw = user.Password;

                            // 1
                            List<Test> AllAvailableTests = _testRepository.GetAllAvailableTests();

                            // 2
                            response = new MyResponse()
                            {
                                Tests = AllAvailableTests
                            };
                            bf.Serialize(ns, response);

                            // 3
                            LogField.Dispatcher.Invoke(new Action(() =>
                            {
                                LogField.Text += DateTime.Now + $" -> Get all available Tests request: {login}\r\n";
                            }));
                            break;

                        // * - Question
                        case "GET_ALL_QUESTIONS":
                            user = request.AuthUser;
                            login = user.Login;
                            passw = user.Password;

                            // 1
                            List<Question> AllQuestions = _questionRepository.GetAllQuestions();

                            // 2
                            response = new MyResponse()
                            {
                                Questions = AllQuestions
                            };
                            bf.Serialize(ns, response);

                            // 3
                            LogField.Dispatcher.Invoke(new Action(() =>
                            {
                                LogField.Text += DateTime.Now + $" -> Get all Questions request: {login}\r\n";
                            }));
                            break;

                        case "GET_QUESTIONS_BY_TEST_ID":
                            user = request.AuthUser;
                            login = user.Login;
                            passw = user.Password;

                            int testId = request.SelectedTestId;

                            // 1
                            List<Question> Questions = _questionRepository.GetQuestionsByTestId(testId);

                            // 2
                            response = new MyResponse()
                            {
                                Questions = Questions
                            };
                            bf.Serialize(ns, response);

                            // 3
                            LogField.Dispatcher.Invoke(new Action(() =>
                            {
                                LogField.Text += DateTime.Now + $" -> Get Questions by TestID {testId} request: {login}\r\n";
                            }));
                            break;

                        case "ADD_QUESTION":
                            user = request.AuthUser;
                            login = user.Login;
                            passw = user.Password;

                            // 1
                            Question newQuestion = request.NewQuestion;
                            _questionRepository.AddQuestion(newQuestion);
                            message = "SUCCESS";

                            // 2
                            response = new MyResponse()
                            {
                                Message = message
                            };
                            bf.Serialize(ns, response);

                            // 3
                            LogField.Dispatcher.Invoke(new Action(() =>
                            {
                                LogField.Text += DateTime.Now + $" -> Add new Question request: {login}\r\n";
                            }));
                            break;

                        case "DEL_QUESTION":
                            user = request.AuthUser;
                            login = user.Login;
                            passw = user.Password;

                            // 1
                            int delQuestionId = request.DelQuestionId;
                            _questionRepository.DelQuestion(delQuestionId);
                            message = "SUCCESS";

                            // 2
                            response = new MyResponse()
                            {
                                Message = message
                            };
                            bf.Serialize(ns, response);

                            // 3
                            LogField.Dispatcher.Invoke(new Action(() =>
                            {
                                LogField.Text += DateTime.Now + $" -> Del Question request: {login}\r\n";
                            }));
                            break;

                        case "ADD_QUESTION_IMAGE":
                            user = request.AuthUser;
                            login = user.Login;
                            passw = user.Password;

                            // 1
                            Question addImageQuestion = request.AddImageQuestion;
                            _questionRepository.UpdateQuestion(addImageQuestion);
                            message = "SUCCESS";

                            // 2
                            response = new MyResponse()
                            {
                                Message = message
                            };
                            bf.Serialize(ns, response);

                            // 3
                            LogField.Dispatcher.Invoke(new Action(() =>
                            {
                                LogField.Text += DateTime.Now + $" -> Add Question Image request: {login}\r\n";
                            }));
                            break;

                        case "DEL_QUESTION_IMAGE":
                            user = request.AuthUser;
                            login = user.Login;
                            passw = user.Password;

                            // 1
                            Question delImageQuestion = request.DelImageQuestion;
                            _questionRepository.UpdateQuestion(delImageQuestion);
                            message = "SUCCESS";

                            // 2
                            response = new MyResponse()
                            {
                                Message = message
                            };
                            bf.Serialize(ns, response);

                            // 3
                            LogField.Dispatcher.Invoke(new Action(() =>
                            {
                                LogField.Text += DateTime.Now + $" -> Delete Question Image request: {login}\r\n";
                            }));
                            break;

                        case "EDIT_QUESTION":
                            user = request.AuthUser;
                            login = user.Login;
                            passw = user.Password;

                            // 1
                            Question editQuestion = request.EditQuestion;
                            _questionRepository.UpdateQuestion(editQuestion);
                            message = "SUCCESS";

                            // 2
                            response = new MyResponse()
                            {
                                Message = message
                            };
                            bf.Serialize(ns, response);

                            // 3
                            LogField.Dispatcher.Invoke(new Action(() =>
                            {
                                LogField.Text += DateTime.Now + $" -> Edit Question request: {login}\r\n";
                            }));
                            break;

                        // * - Answer
                        case "GET_ALL_ANSWERS":
                            user = request.AuthUser;
                            login = user.Login;
                            passw = user.Password;

                            // 1
                            List<Answer> AllAnswers = _answerRepository.GetAllAnswers();

                            // 2
                            response = new MyResponse()
                            {
                                Answers = AllAnswers
                            };
                            bf.Serialize(ns, response);

                            // 3
                            LogField.Dispatcher.Invoke(new Action(() =>
                            {
                                LogField.Text += DateTime.Now + $" -> Get all Answers request: {login}\r\n";
                            }));
                            break;

                        case "ADD_ANSWER":
                            user = request.AuthUser;
                            login = user.Login;
                            passw = user.Password;

                            // 1
                            Answer newAnswer = request.NewAnswer;
                            _answerRepository.AddAnswer(newAnswer);
                            message = "SUCCESS";

                            // 2
                            response = new MyResponse()
                            {
                                Message = message
                            };
                            bf.Serialize(ns, response);

                            // 3
                            LogField.Dispatcher.Invoke(new Action(() =>
                            {
                                LogField.Text += DateTime.Now + $" -> Add new Answer request: {login}\r\n";
                            }));
                            break;

                        case "DEL_ANSWER":
                            user = request.AuthUser;
                            login = user.Login;
                            passw = user.Password;

                            // 1
                            int delAnswerId = request.DelAnswerId;
                            _answerRepository.DelAnswer(delAnswerId);
                            message = "SUCCESS";

                            // 2
                            response = new MyResponse()
                            {
                                Message = message
                            };
                            bf.Serialize(ns, response);

                            // 3
                            LogField.Dispatcher.Invoke(new Action(() =>
                            {
                                LogField.Text += DateTime.Now + $" -> Del Answer request: {login}\r\n";
                            }));
                            break;

                        case "EDIT_ANSWER":
                            user = request.AuthUser;
                            login = user.Login;
                            passw = user.Password;

                            // 1
                            Answer editAnswer = request.EditAnswer;
                            _answerRepository.UpdateAnswer(editAnswer);
                            message = "SUCCESS";

                            // 2
                            response = new MyResponse()
                            {
                                Message = message
                            };
                            bf.Serialize(ns, response);

                            // 3
                            LogField.Dispatcher.Invoke(new Action(() =>
                            {
                                LogField.Text += DateTime.Now + $" -> Edit Answer request: {login}\r\n";
                            }));
                            break;

                        // **********

                        case "FINISH_TEST":
                            user = request.AuthUser;
                            login = user.Login;
                            passw = user.Password;

                            // 1
                            List<PassedAnswer> passedAnswers = request.NewPassedAnswers;
                            List<PassedQuestion> passedQuestions = request.NewPasedQuestions;
                            PassedTest passedTest = request.NewPassedTest;


                            _passedAnswerRepository.AddPassedAnswers(passedAnswers);
                            _passedQuestionRepository.AddPassedQuestions(passedQuestions);
                            _passedTestRepository.AddPassedTest(passedTest);

                            message = "SUCCESS";

                            // 2
                            response = new MyResponse()
                            {
                                Message = message
                            };
                            bf.Serialize(ns, response);

                            // 3
                            LogField.Dispatcher.Invoke(new Action(() =>
                            {
                                LogField.Text += DateTime.Now + $" -> Add new Passed Test request: {login}\r\n";
                            }));
                            break;

                        case "GET_ALL_PASSED_TESTS":
                            user = request.AuthUser;
                            login = user.Login;
                            passw = user.Password;

                            // 1
                            List<PassedTest> AllPassedTests = _passedTestRepository.GetAllPassedTests();

                            // 2
                            response = new MyResponse()
                            {
                                PassedTests = AllPassedTests
                            };
                            bf.Serialize(ns, response);

                            // 3
                            LogField.Dispatcher.Invoke(new Action(() =>
                            {
                                LogField.Text += DateTime.Now + $" -> Get all Passed Tests request: {login}\r\n";
                            }));
                            break;
                    }

                    // 3 
                    ns.Close();
                    acceptor.Close();
                }


            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message, "Servers Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }




        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged(String propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}

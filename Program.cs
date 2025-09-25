using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Numerics;
using System.Security;
using System.Threading; //to make it stop for a sec
using static dotNET_Assignment1_25515368.Program;

/*
 .NET Assignment 1
DOTNET Hospital Management Systems
25515368 Yunseo Park 
 */


namespace dotNET_Assignment1_25515368

{
    public delegate int ReturnOptionChoice(int menuLength); //Delegate for OptionChoice method

    static class MenuExtension //can be extension for Doctor, patient, Admin
    {
        public static void MenuUI(this User u)
        {
            SystemUI.Banner();
            Console.WriteLine($"|          {u.Role} Menu             |");
            Console.WriteLine("---------------------------------------");
        }
        public static void MyDetail(this User u)
        {
            Console.WriteLine($"{u.firstName} {u.lastName}'s Details \n");
            Console.WriteLine($"Patient ID: {u.ID}" +
                $"Full Name: {u.firstName} {u.lastName} \n" +
                $"Address: {u.Address}\n" +
                $"Email: {u.Email}\n" +
                $"Phone: {u.Phone}");
        }
        public static void PatientMenu(this User u)
        {
            Console.WriteLine("Please choose an option: ");
            Console.WriteLine(
                "1. List patient details \n" + //MyDetail
                "2. List my doctor details \n" +
                "3. List all appointments\n" +
                "4. Book appointment\n" +
                "5. Exit to Login\n" +
                "6. Exit System\n"
                );
        }
        public static void DoctorMenu(this User u)
        {
            Console.WriteLine("Please choose an option: ");
            Console.WriteLine(
                "1. List doctor details \n" + //MyDetail
                "2. List patients \n" +
                "3. List appointments\n" +
                "4. Check particular patient\n" +
                "5. List appointments with patient\n" +
                "6. Logout\n" +
                "7. Exit\n"
                );
        }
        public static void AdminMenu(this User u)
        {
            Console.WriteLine("Please choose an option: ");
            Console.WriteLine(
                "1. List all doctors \n" +
                "2. Check doctor details \n" +
                "3. List all paitents\n" +
                "4. Check patient details\n" +
                "5. Add doctor\n" +
                "6. Add patient\n" +
                "7. Logout\n" +
                "8. Exit\n"
                );
        }
    }

    internal class Program
    {
        public static class SystemUI
        {
            public static void Banner()
            {
                Console.WriteLine("------------------------------------");
                Console.WriteLine("| DOTNET Hospital Management System |");
                Console.WriteLine("------------------------------------");
            }
            //This prints Login page UI
            public static void LoginUI()
            {
                Console.WriteLine("|             Login                  |");
                Console.WriteLine("-------------------------------------");
            }
        }

        static bool ValidateUser(Dictionary<string, User> UserList, string ID, string pw, out User user)
            {
                foreach (var U in UserList)
                {
                    if (U.Value.ID.Equals(ID) && U.Value.Password.Equals(pw)) 
                    {
                        user = U.Value;
                        return true; 
                    }
                }
                user = null;
                return false;
            }

        public static int OptionChoice(int menuLength)
        {  // this handles User's Menu choice with input validation
            int chosenOption;
            while (true)
            {
                string userChoice = Console.ReadLine();
                try {
                    chosenOption = Convert.ToInt32(userChoice);
                    if (Convert.ToInt32(userChoice) >= 1 && Convert.ToInt32(userChoice) <= menuLength)
                    {
                        chosenOption = Convert.ToInt32(userChoice);
                        return chosenOption;
                    }
                    else
                    {
                        Console.WriteLine($"Type between 1 - {menuLength} : ");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine($"Type number! \n;");

                }

            }
           // return chosenOption;
        }

        static void backToMenu() {
            Console.WriteLine("Press any key to go back to menu");
            while (Console.KeyAvailable) {
                Console.ReadKey();
            }
        }

        static void HandleNotFoundUser(User? user) {
            if (user is null) {
                Console.WriteLine($"User NotFound \n");
            }
            else
            {
                HandleFile.printUserDetails(user);
            }
        }

        static Dictionary<string, User> UpdateDB() {
                string path = "DOTNET_Hospital_List.txt";
                Dictionary<string, User> UserList = new Dictionary<string, User>();
                UserList = HandleFile.getDataFromFile(path);
                return UserList;
            }

        static bool AdminMenuOptions(Admin loggedInUser, int OptionLength)
            {
            bool OptionLoop = true;
            bool exit = false;
            while (OptionLoop)
            {
                Console.Clear();
            
                SystemUI.Banner();
                Console.WriteLine("|          Admin Menu                |");
                Console.WriteLine("-------------------------------------\n");
                Console.WriteLine($"Welcome {loggedInUser.Role} {loggedInUser.firstName} {loggedInUser.lastName}\n");

                loggedInUser.AdminMenu();
                int chosenOption = OptionChoice(OptionLength);  // this handles User's Menu choice with input validation

                string path = "DOTNET_Hospital_List.txt";
                Dictionary<string, User> UserList = new Dictionary<string, User>();
                UserList = HandleFile.getDataFromFile(path);

                Dictionary<string, User> Doctors = new Dictionary<string, User>();
                Doctors = HandleFile.getUserByRole(UserList, "Doctor");

                Dictionary<string, User> Patients = new Dictionary<string, User>();
                Patients = HandleFile.getUserByRole(UserList, "Patient");

                switch (chosenOption)
                {
                    case 1: //List Doctors
                        Console.Clear();
                        SystemUI.Banner();
                        Console.WriteLine("|          All Doctors              |");
                        Console.WriteLine("-------------------------------------\n");
                        HandleFile.printUserDetails(Doctors);
                        backToMenu();
                        Console.ReadKey();//Wait for Key Press -> shows menu
                        continue;
                    case 2: //Check Doctor Details
                        Console.Clear();
                        SystemUI.Banner();
                        Console.WriteLine("|             Doctor Detils          |");
                        Console.WriteLine("-------------------------------------\n");
                        Console.WriteLine("Please enter the ID fo the doctor: ");
                        string DInputId = Console.ReadLine();
                        Console.WriteLine("");
                        User getDoctor = new Doctor();
                        getDoctor = HandleFile.getUserById(Doctors, DInputId);
                        HandleNotFoundUser(getDoctor);
                        //HandleFile.printUserDetails(getDoctor);
                        backToMenu();
                        Console.ReadKey();
                        continue;
                    case 3: //List all Patients
                        Console.Clear();
                        SystemUI.Banner();
                        Console.WriteLine("|          All Patients             |");
                        Console.WriteLine("-------------------------------------\n");
                        HandleFile.printUserDetails(Patients);
                        Console.ReadKey();
                        backToMenu();
                        continue;
                    case 4: //Check Patient Details
                        Console.Clear();
                        SystemUI.Banner();
                        Console.WriteLine("|          Patients  Detail          |");
                        Console.WriteLine("-------------------------------------\n");
                        Console.WriteLine("Please enter the ID fo the Patient: ");
                        string PInputId = Console.ReadLine();
                        Console.WriteLine("");
                        User getPatient = new Patient();
                        getPatient = HandleFile.getUserById(Patients,PInputId);
                        HandleNotFoundUser(getPatient);
                        //HandleFile.printUserDetails(getPatient);

                        backToMenu();
                        Console.ReadKey();
                        continue;
                    case 5: //Add Doctor
                        Console.Clear();
                        SystemUI.Banner();
                        Console.WriteLine("|          Add  Doctor               |");
                        Console.WriteLine("-------------------------------------\n");
                        loggedInUser.AddUser("Doctor");
                        backToMenu();
                        Console.ReadKey();
                        continue;
                    case 6: //Add Patient
                        Console.Clear();
                        SystemUI.Banner();
                        Console.WriteLine("|          Add  Patient              |");
                        Console.WriteLine("-------------------------------------\n");
                        loggedInUser.AddUser("Patient");
                        backToMenu();
                        Console.ReadKey();
                        continue;
                    case 7: //Exit to Login
                        OptionLoop = false;
                        break;
                    default: //Exit System
                        OptionLoop = false;
                        exit = true;
                         break;

                }
            }
            return exit;
        }

        static bool DoctorMenuOptions(Doctor loggedInUser, int OptionLength)
            {
            string path = "DOTNET_Hospital_List.txt";
            Dictionary<string, User> UserList = new Dictionary<string, User>();
            UserList = HandleFile.getDataFromFile(path);


            Dictionary<string, User> Doctors = new Dictionary<string, User>();
            Doctors = HandleFile.getUserByRole(UserList, "Doctor");

            Dictionary<string, User> Patients = new Dictionary<string, User>();
            Patients = HandleFile.getUserByRole(UserList, "Patient");
            //Console.WriteLine($"Patients: {Patients.Count}");

            List<Appointment> Appointments = new List<Appointment>();
            Appointments = HandleFile.getAppointmentFromFile("DOTNET_AppointmentList.txt");
           // File.WriteAllText("DOTNET_AppointmentList.txt", string.Empty); //this is to empty the file for the test
            bool OptionLoop = true;
            bool exit = false;
            while (OptionLoop)
                {
                
                Console.Clear();
                SystemUI.Banner();
                Console.WriteLine("|          Doctor Menu              |");
                Console.WriteLine("-------------------------------------");
                Console.WriteLine($"Welcome {loggedInUser.Role} {loggedInUser.firstName} {loggedInUser.lastName}\n");

                loggedInUser.DoctorMenu();
                   int  chosenOption = OptionChoice(OptionLength);  // this handles User's Menu choice with input validation
                    switch (chosenOption)
                    {
                        case 1: //List doctor Details (my detail)
                        Console.Clear();
                        SystemUI.Banner();
                        Console.WriteLine("|          My Details               |");
                        Console.WriteLine("-------------------------------------");
                        HandleFile.printUserDetails(loggedInUser);
                            backToMenu();
                            Console.ReadKey();
                            continue;
                        case 2://List patients
                        Console.Clear();
                        SystemUI.Banner();
                        Console.WriteLine("|          My Patients               |");
                        Console.WriteLine("-------------------------------------");

                        loggedInUser.showMyPatients(Appointments, Patients);
                            backToMenu();
                            Console.ReadKey();
                            continue;
                        case 3://List appointments
                        Console.Clear();
                        SystemUI.Banner();
                        Console.WriteLine("|          All Appointments          |");
                        Console.WriteLine("-------------------------------------");
                        
                            loggedInUser.showMyAppointments(Appointments);
                            backToMenu();
                            Console.ReadKey();
                            continue;
                        case 4: //check particular patient
                        Console.Clear();
                        SystemUI.Banner();
                        Console.WriteLine("|       Check Patient Details          |");
                        Console.WriteLine("---------------------------------------\n");
                        Console.WriteLine("Please enter the ID fo the Patient: ");
                            string PInputId = Console.ReadLine();
                            Console.WriteLine("");
                            User getPatient = new Patient();
                            getPatient = HandleFile.getUserById(Patients, PInputId);
                            HandleNotFoundUser(getPatient);
                        
                            backToMenu();
                            Console.ReadKey();
                            continue;
                        case 5: //List appointments with patient
                        Console.Clear();
                        SystemUI.Banner();
                        Console.WriteLine("|       Appointment With               |");
                        Console.WriteLine("---------------------------------------\n");
                        Console.WriteLine("Enter the ID of the patient you would like to view appointments for: ");
                            string PatientID = Console.ReadLine();
                            Console.WriteLine("\n");

                            loggedInUser.showAppointmentsWithPatients(Appointments, Patients, PatientID);
                            backToMenu();
                            Console.ReadKey();
                            continue;
                        case 6: //Exit to Login
                            OptionLoop = false;
                            break;
                        default: //Exit System
                            OptionLoop = false;
                            exit = true;
                            break;

                    }
                }
            return exit;
            }

        static bool PatientMenuOptions (Patient loggedInUser, int OptionLength)
            {
            string path = "DOTNET_Hospital_List.txt";
            Dictionary<string, User> UserList = new Dictionary<string, User>();
            UserList = HandleFile.getDataFromFile(path);

            Dictionary<string, User> Doctors = new Dictionary<string, User>();
            Doctors = HandleFile.getUserByRole(UserList, "Doctor");

            Dictionary<string, User> Patients = new Dictionary<string, User>();
            Patients = HandleFile.getUserByRole(UserList, "Patient");

            bool OptionLoop = true;
                bool exit = false;
                while (OptionLoop)
                {
                Console.Clear();
                SystemUI.Banner();
                Console.WriteLine("|             Patient Menu           |");
                Console.WriteLine("-------------------------------------");
                Console.WriteLine($"Welcome {loggedInUser.Role} {loggedInUser.firstName} {loggedInUser.lastName}\n");

                loggedInUser.PatientMenu();
                    int chosenOption = OptionChoice(OptionLength);  // this handles User's Menu choice with input validation
                    switch (chosenOption)
                    {
                        case 1: //List patient deatils
                        Console.Clear();
                        SystemUI.Banner();
                        Console.WriteLine("|             My Details             |");
                        Console.WriteLine("-------------------------------------");
                        HandleFile.printUserDetails(loggedInUser);
                        backToMenu();
                        Console.ReadKey();
                        continue;
                        case 2: //list my doctor details
                        Console.Clear();
                        SystemUI.Banner();
                        Console.WriteLine("|             My Doctor              |");
                        Console.WriteLine("-------------------------------------");
                        loggedInUser.showMyDoctorDetail(OptionChoice);
                        backToMenu();
                        Console.ReadKey();
                        continue;
                        case 3: //List appointments
                        Console.Clear();
                        SystemUI.Banner();
                        Console.WriteLine("|          My Appointments          |");
                        Console.WriteLine("-------------------------------------");
                        loggedInUser.showMyAppointments(HandleFile.getAppointmentFromFile("DOTNET_AppointmentList.txt"));
                        backToMenu();
                        Console.ReadKey();
                        continue;
                        case 4: //Book appointment
                        Console.Clear();
                        SystemUI.Banner();
                        Console.WriteLine("|          Book Appointment          |");
                        Console.WriteLine("-------------------------------------");
                        loggedInUser.BookAppointment(OptionChoice);
                        backToMenu();
                        Console.ReadKey();
                        continue;
                        case 5: //Exit to Login
                        OptionLoop = false;
                            break;
                        default: //Exit System
                        OptionLoop = false;
                            exit = true;
                            break;
                    }
                }
            return exit;
            }

        static void Main(string[] args)
            {
                //int userOptionInput; //user menu choice
                string path = "DOTNET_Hospital_List.txt";
                string path_appointment = "DOTNET_AppointmentList.txt";
                FileStream UserListFile = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                //how will i determine the role and how to store the details?
                //string id, pw = "";

                Admin admin = new Admin("david", "peterson", "abc", "123");
                //Console.WriteLine(admin.Role);
                UserListFile.Close();
                FileStream AppointmentList = new FileStream(path_appointment, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                AppointmentList.Close();

            //reset txt files
            //File.WriteAllText(path, string.Empty); //this is to empty the file for the test
            //File.WriteAllText("DOTNET_AppointmentList.txt", string.Empty); //this is to empty the file for the test

            string AdminInfo = $"{admin.ID},{admin.Password},{admin.Role},{admin.firstName},{admin.lastName}";
            if (!File.Exists(path) || new FileInfo(path).Length ==0 ) //initializing Admin info
            {
                File.WriteAllText(path, AdminInfo);
            }
          
            //This is a test code/
            string printfile = File.ReadAllText(path);
            //Console.WriteLine("this is the user txt file {0}", printfile); //This is to read the UserList file

            User loggedInUser;
                while (true)
                {
                    SystemUI.Banner();
                    SystemUI.LoginUI();
                    string id, pw = ""; // need to reset, unless it will keep previous input

                    Console.Write("ID: ");
                    id = Console.ReadLine(); //id should be unique

                    Console.Write("Password: ");

                    //reference: https://learn.microsoft.com/en-us/dotnet/api/system.security.securestring?view=net-9.0
                        ConsoleKeyInfo pwInput; //ConsoleKey shows what kind of key is typed e.g str, enter, backspace ..etc
                        while(true)
                        {
                            pwInput = Console.ReadKey(intercept: true); //dont show the input on the console
                        if (pwInput.Key == ConsoleKey.Enter) break;

                            pw += pwInput.KeyChar;
                            Console.Write("*"); //masking pw
                            }
                        //Console.WriteLine($"pw : {pw}");// pw masking works
                        Console.WriteLine();

                        Dictionary<string, User> Data;
                        Data = HandleFile.getDataFromFile(path);
                    
                        if (ValidateUser(Data, id, pw, out User user))
                         {
                            Console.WriteLine("Valid Credentials \n\n");
                            Thread.Sleep(1000); //wait for 1 sec
                            Console.Clear(); //clear the console screen

                            bool exit = false; //this controls wether the user wants to end this system

                            loggedInUser = user;

                            SystemUI.Banner();
                            loggedInUser.MenuUI();

                            Console.WriteLine($"Welcome {user.Role} {user.firstName} {user.lastName}\n");
                            //pull out this part out of the while loop
                            //int chosenOption;
                            if (loggedInUser is Admin adminUser)
                            {
                            exit = AdminMenuOptions(adminUser, 8);
                            }
                            else if (loggedInUser is Doctor DoctorUser)
                            {
                            exit = DoctorMenuOptions(DoctorUser, 7);
                            }
                            else if(loggedInUser is Patient PatientUser)
                            {
                            exit = PatientMenuOptions(PatientUser, 6);
;                           }

                            // This condition handles last two option on the menu;
                            if (exit) // exit = end the system
                            {
                            GC.Collect(); // Gargabe collection after user exits the system
                            break;
                            }
                            else //logout and go back to login screen
                            {
                            loggedInUser = null;
                            Console.Clear();
                            continue;
                            }

                        }
                        else 
                        {
                        Console.WriteLine("Wrong ID/Password try again\n");
                        Thread.Sleep(1000); //wait for 1 sec
                        Console.Clear();  
                        continue; 
                        }

               /* //This code was utilized before exit was handled - ignore this part. This part is to test the progress
                 Console.WriteLine("If you want to Log out, press L.\n " +
                   "For the Exit, press E \n");
                ConsoleKeyInfo LoopKey= Console.ReadKey();
                if (LoopKey.Key==ConsoleKey.L) { loggedInUser=null; GC.Collect(); Console.Clear(); continue; } //GC.Collect() after user logs out
                else if (LoopKey.Key == ConsoleKey.E) { break; } 
               */

                }//end of while in main
            Console.Clear();
            Console.WriteLine("System Closing ... Press any key one more time to exit");
            Console.ReadKey();
          
            }//end of main
        }//end of internal program class
    
}//end of namespace

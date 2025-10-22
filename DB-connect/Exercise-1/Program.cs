using Exercise_1.db_operations;
using System;
using System.Text.RegularExpressions;
class Program
{
    static void CenterText(string text)
    {
        int windowWidth = Console.WindowWidth;
        int spaces = (windowWidth - text.Length) / 2;

        if (spaces < 0) spaces = 0; 
        Console.WriteLine(new string(' ', spaces) + text);
    }

    static void Main()
    {
        try
        {
            /* Application code begins here*/
            Console.ForegroundColor = ConsoleColor.Magenta;
            CenterText("---------------------------------");
            CenterText("      -APPLICATION RUNNING-      ");
            CenterText("---------------------------------");
            Console.ResetColor();

            /****** -Applicaton main code starts- ******/
            CenterText("--------------------------");
            CenterText("Employee Management System");
            CenterText("--------------------------");
            CenterText("Welcome User");
            Console.WriteLine();

            string userChoice;
            string pattern = @"^[1-9]$";
            do 
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Yellow;
                CenterText("******************************");
                Console.ForegroundColor = ConsoleColor.Red;
                CenterText("Available operations");
                Console.ForegroundColor = ConsoleColor.Yellow;
                CenterText("******************************");
                Console.ForegroundColor = ConsoleColor.Green;
                CenterText(" 1.View available tables \n 2.View table data \n 3.Filter table data \n 4.Insert data \n 5.Update data \n 6.Delete data \n 7.Call SP with param \n 8.Call SP for multiple result \n 9.Exit");
              
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.Write("Enter Operation number [ex:1] > ");
                Console.ResetColor();
                userChoice = Console.ReadLine();

                while (userChoice == null || !Regex.IsMatch(userChoice, pattern))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("Enter valid choice > ");
                    Console.ResetColor();
                    userChoice = Console.ReadLine();
                }

                switch (userChoice)
                {
                    case "1":
                        {
                            Choice_1();
                            break;
                        }
                    case "2":
                        {
                            Choice_2();
                            break;
                        }
                    case "3":
                        {
                            Choice_3();
                            break;
                        }
                    case "4":
                        {
                            Choice_4();
                            break;
                        }
                    case "5":
                        {
                            Choice_5();
                            break;
                        }
                    case "6":
                        {
                            Choice_6();
                            break;
                        }
                    case "7":
                        {
                            Choice_7();
                            break;
                        }
                    case "8":
                        {
                            Choice_8();
                            break;
                        }
                }

            } while(userChoice != "9");





            /****** -Applicaton main code ends- ******/

            /* Application code ends here*/
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("---------------------------------");
            Console.WriteLine("-APPLICATION CLOSED-");
            Console.WriteLine("---------------------------------");
            Console.ResetColor();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            

        }
        catch(Exception ex)  
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Error : {0}",ex);
            Console.WriteLine("Error Message : {0}",ex.ToString());
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
}



    /*Functions used in this class*/

    // Choice 1 starts here
    public static void Choice_1()
    {
        try
        {
            List<string> tables = viewAllTables.viewTables();
            if (tables == null || tables.Count == 0)
            {
                Console.WriteLine("No tables available");
            }
            else
            {
                int index = 1;
                foreach (string table in tables)
                {
                    Console.WriteLine("{0}.{1}", index, table);
                    index++;
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine("Error : at Choice 1");
        }

    }
    // Choice 1 ends here

    // Choice 2 starts here
    public static void Choice_2()
    {
        try
        {
            List<string> tables = viewAllTables.viewTables();
            if (tables == null || tables.Count == 0)
            {
                Console.WriteLine("No tables available");
            }
            else
            {
                int index = 1;
                foreach (string table in tables)
                {
                    Console.WriteLine("{0}.{1}", index, table);
                    index++;
                }

                //Get input from user
                Console.WriteLine();
                Console.WriteLine("Enter table number [ex:1] > ");

                //input validation
                bool boolCheck = int.TryParse(Console.ReadLine(),out int userInputTable);
                while (!boolCheck || tables.Count < userInputTable)
                {
                    Console.WriteLine("Enter the valid number!");
                    Console.Write("> ");
                    boolCheck = int.TryParse(Console.ReadLine(), out userInputTable);
                }
                displayData.DisplayAll(tables[userInputTable - 1]); // Display all row in table
            }
        }
        catch(Exception ex)
        {
            Console.WriteLine("Error : at Choice 2");
        }
    }
    // Choice 2 ends here

    // Choice 3 starts here
    public static void Choice_3()
    {
        try
        {
            List<string> tables = viewAllTables.viewTables();
            if (tables == null || tables.Count == 0)
            {
                Console.WriteLine("No tables available");
            }
            else
            {
                int index = 1;
                foreach (string table in tables)
                {
                    Console.WriteLine("{0}.{1}", index, table);
                    index++;
                }

                //Get table name from user
                Console.WriteLine();
                Console.WriteLine("Enter table number [ex:1] > ");
                //int userInputTable = Convert.ToInt16(Console.ReadLine());
                bool boolCheck = int.TryParse(Console.ReadLine(), out int userInputTable);
                while (!boolCheck || tables.Count < userInputTable)
                {
                    Console.WriteLine("Enter the valid number!");
                    Console.Write("> ");
                    boolCheck = int.TryParse(Console.ReadLine(), out userInputTable);
                }

                //Get column name to filter
                List<string> columns = GetColumn.GetColumns(tables[userInputTable-1]);
                index = 1;
                foreach(var column in columns)
                {
                    Console.WriteLine("{0}. {1}",index,column);
                    index++;
                }
                Console.WriteLine();
                Console.Write("Enter Column number which you want to filter > ");
                //int userInputColumn = Convert.ToInt16(Console.ReadLine());
                bool boolCheck2 = int.TryParse(Console.ReadLine(), out int userInputColumn);
                while (!boolCheck2  || columns.Count < userInputColumn)
                {
                    Console.WriteLine("Enter the valid number!");
                    Console.Write("> ");
                    boolCheck2 = int.TryParse(Console.ReadLine(), out userInputColumn);
                }

                //Get value to change
                Console.Write("Enter value to filter > ");
                string userInputValue = Console.ReadLine();
                while(string.IsNullOrEmpty(userInputValue))
                {
                    Console.Write("Enter valid value > ");
                    userInputValue = Console.ReadLine();
                }

                //Call the filter method and pass 3 values
                getData.getDetail(tables[userInputTable-1], columns[userInputColumn-1], userInputValue);

            }

        }
        catch(Exception ex)
        {
            Console.WriteLine("Error :  at Choice 3");
        }
    }
    // Choice 3 ends here


    // Choice 4 starts here
    public static void Choice_4()
    {
        try
        {
            List<string> tables = viewAllTables.viewTables();
            if (tables == null || tables.Count == 0)
            {
                Console.WriteLine("No tables available");
            }
            else
            {
                int index = 1;
                foreach (string table in tables)
                {
                    Console.WriteLine("{0}.{1}", index, table);
                    index++;
                }

                //Get table name from user
                Console.WriteLine();
                Console.WriteLine("Enter table number [ex:1] > ");
                //int userInputTable = Convert.ToInt16(Console.ReadLine());
                bool boolCheck = int.TryParse(Console.ReadLine(), out int userInputTable);
                while (!boolCheck || tables.Count < userInputTable)
                {
                    Console.WriteLine("Enter the valid number!");
                    Console.Write("> ");
                    boolCheck = int.TryParse(Console.ReadLine(), out userInputTable);
                }

                //Get column name to filter
                List<string> columns = GetColumn.GetColumns(tables[userInputTable - 1]);
                Console.WriteLine();


                //Get values for columns
                List<string> values = new List<string>();
                string val;

                for (int i=0;i<columns.Count;i++)
                {
                    Console.Write("Enter {0} : ", columns[i]);
                    val = Console.ReadLine();
                    while(string.IsNullOrEmpty(val))
                    {
                        Console.Write("Please Enter valid input > ");
                        val = Console.ReadLine();
                    }
                    values.Add(val);
                }

                //Call insert method
                InsertData.Insert(tables[userInputTable - 1], columns, values);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error :  at Choice 4");
            Console.WriteLine(ex.Message);
        }
    }
    // Choice 4 ends here

    // Choice 5 starts here
    public static void Choice_5()
    {
        try
        {
            List<string> tables = viewAllTables.viewTables();
            if (tables == null || tables.Count == 0)
            {
                Console.WriteLine("No tables available");
            }
            else
            {
                int index = 1;
                foreach (string table in tables)
                {
                    Console.WriteLine("{0}.{1}", index, table);
                    index++;
                }

                //Get table name from user
                Console.WriteLine();
                Console.WriteLine("Enter table number [ex:1] > ");
                //int userInputTable = Convert.ToInt16(Console.ReadLine());
                bool boolCheck = int.TryParse(Console.ReadLine(), out int userInputTable);
                while (!boolCheck || tables.Count < userInputTable)
                {
                    Console.WriteLine("Enter the valid number!");
                    Console.Write("> ");
                    boolCheck = int.TryParse(Console.ReadLine(), out userInputTable);
                }

                //Get id to filter
                List<string> idValues = GetID.Getid(tables[userInputTable-1]);
                index = 1;
                foreach (string id in idValues)
                {
                    Console.WriteLine("{0}. {1}",index,id);
                    index++;
                }
                Console.WriteLine();
                Console.Write("Enter id number [ex:press 1] > ");
                //int userInputID = Convert.ToInt16(Console.ReadLine());
                bool boolCheck2 = int.TryParse(Console.ReadLine(), out int userInputID);
                while (!boolCheck2 || idValues.Count < userInputID)
                {
                    Console.Write("Enter the valid number!");
                    Console.Write("> ");
                    boolCheck2 = int.TryParse(Console.ReadLine(), out userInputID);
                }

                //Get column id name in table
                List<string> columnIDNames =  GetColumn.GetColumns(tables[userInputTable - 1]);

                //Get column name to update
                List<string> columns = GetColumn.GetColumns(tables[userInputTable - 1]);
                Console.WriteLine();
                Console.Write("Enter Column number which you want to update [ex: press 1] > ");
                //int userInputColumn = Convert.ToInt16(Console.ReadLine());
                bool boolCheck3 = int.TryParse(Console.ReadLine(), out int userInputColumn);
                while (!boolCheck3 || columns.Count < userInputColumn)
                {
                    Console.WriteLine("Enter the valid number!");
                    Console.Write("> ");
                    boolCheck3 = int.TryParse(Console.ReadLine(), out userInputColumn);
                }

                //Get value to change
                Console.Write("Enter value to update > ");
                string userInputValue = Console.ReadLine();
                while(string.IsNullOrEmpty(userInputValue))
                {
                    Console.Write("Enter valid value > ");
                    userInputValue = Console.ReadLine();
                }

                //Call the filter method and pass 3 values
                updateData.updateValue(tables[userInputTable - 1], columns[userInputColumn - 1], userInputValue, columnIDNames[0],idValues[userInputID-1]);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error :  at Choice 5");
        }
    }
    // Choice 5 ends here

    // Choice 6 starts here
    public static void Choice_6()
    {
        try
        {
            List<string> tables = viewAllTables.viewTables();
            if (tables == null || tables.Count == 0)
            {
                Console.WriteLine("No tables available");
            }
            else
            {
                int index = 1;
                foreach (string table in tables)
                {
                    Console.WriteLine("{0}.{1}", index, table);
                    index++;
                }

                //Get table name from user
                Console.WriteLine();
                Console.WriteLine("Enter table number [ex:1] > ");
                //int userInputTable = Convert.ToInt16(Console.ReadLine());
                bool boolCheck = int.TryParse(Console.ReadLine(), out int userInputTable);
                while (!boolCheck || tables.Count < userInputTable)
                {
                    Console.WriteLine("Enter the valid number!");
                    Console.Write("> ");
                    boolCheck = int.TryParse(Console.ReadLine(), out userInputTable);
                }

                //Get id to filter
                List<string> idValues = GetID.Getid(tables[userInputTable - 1]);
                index = 1;
                foreach (string id in idValues)
                {
                    Console.WriteLine("{0}. {1}", index, id);
                    index++;
                }
                Console.WriteLine();
                Console.Write("Enter id number [ex:press 1] > ");
                //int userInputID = Convert.ToInt16(Console.ReadLine());
                bool boolCheck2 = int.TryParse(Console.ReadLine(), out int userInputID);
                while (!boolCheck2 || idValues.Count < userInputID)
                {
                    Console.Write("Enter the valid number!");
                    Console.Write("> ");
                    boolCheck2 = int.TryParse(Console.ReadLine(), out userInputID);
                }

                //Get column id name in table
                List<string> columnIDNames = GetColumn.GetColumns(tables[userInputTable - 1]);

                DeleteData.DeleteRecord(tables[userInputTable - 1], columnIDNames[0], idValues[userInputID - 1]);
            }
            }
        catch (Exception ex)
        {
            Console.WriteLine("Error :  at Choice 6");
        }
    }
    // Choice 6 ends here

    // Choice 7 starts here
    public static void Choice_7()
    {
        try
        {
            List<string> tables = viewAllTables.viewTables();
            if (tables == null || tables.Count == 0)
            {
                Console.WriteLine("No tables available");
            }
            else
            {
                int index = 1;
                foreach (string table in tables)
                {
                    Console.WriteLine("{0}.{1}", index, table);
                    index++;
                }

                //Get input from user
                Console.WriteLine();
                Console.WriteLine("Enter table number [ex:1] > ");
                //int userInputTable = Convert.ToInt16(Console.ReadLine());
                bool boolCheck = int.TryParse(Console.ReadLine(), out int userInputTable);
                while (!boolCheck || tables.Count < userInputTable)
                {
                    Console.WriteLine("Enter the valid number!");
                    Console.Write("> ");
                    userInputTable = Convert.ToInt16(Console.ReadLine());
                }
                SP_with_Param.CallSp(tables[userInputTable-1]);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error : at Choice 2");
        }
    }
    // Choice 7 ends here

    // Choice 8 starts here
    public static void Choice_8()
    {
        try
        {
            SP_Table_Bind.GetAllTableData();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error :  at Choice 8");
        }
    }
    // Choice 8 ends here


}
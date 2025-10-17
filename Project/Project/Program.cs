using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //گرفتن نام هتل از اولین مهمان
            Console.Write("Welcome, you are our very first guest! While thanking you for choosing our Hotel as your accommodation, please choose a name for our newly established Hotel as the first valued guest of ours: ");
            string hotelname = Console.ReadLine();
            Console.WriteLine();
            Console.WriteLine(hotelname + "! What a beautiful name! thank you very much.");
            Console.WriteLine();
            Console.WriteLine("       ....     ....");
            Console.WriteLine("      ......   ......");
            Console.WriteLine("     ........ ........");
            Console.WriteLine("     .................");
            Console.WriteLine("      ...............");
            Console.WriteLine("       .............");
            Console.WriteLine("         ..........");
            Console.WriteLine("          ........");
            Console.WriteLine("            ....");
            Console.WriteLine("             ..");
            Console.WriteLine();

            //گرفتن تعداد اتاق ها و ساختن لیست اتاق ها با آرایه ای از جنس رشته و پر کردن هر اتاق با اسپیس
            Console.Write("Please enter the number of rooms in '" + hotelname + "' Hotel: ");
            int roomCount = Int32.Parse(Console.ReadLine());
            string[] roomArray = new string[roomCount];
            for (int i = 0; i < roomArray.Length; i++)
            {
                roomArray[i] = " ";
            }

            //ساختن یک آرایه برای اتاق هایی که پس از ترخیص مهمانان احتیاج به نظافت دارند. اتاق هارو با اسپیس پر میکنیم،در صورت نیاز به نظافت جای اسپیس ستاره میزاریم
            string[] RoomCleanArray = new string[roomCount];
            for (int i = 0; i < RoomCleanArray.Length; i++)
            {
                RoomCleanArray[i] = " ";
            }

            int GuestCounter = 0;
            //برای تکرار بینهایت برنامه، با فلگ یک حلقه نامعین میسازیم
            int flag1 = 1;

            while (flag1 == 1)
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("Enter the number of the option you want:");
                Console.WriteLine();
                Console.WriteLine("1.  Guest reception");
                //پذیرش مهمان با دریافت نام خانوادگی، کد ملی، تاریخ پذیرش

                Console.WriteLine("2.  Viewing the number of empty room's");
                //مشاهده‌ی تعداد اتاق های خالی

                Console.WriteLine("3.  Viewing the number of full room's");
                //مشاهده‌ی تعداد اتاق های پر mmmmmm

                Console.WriteLine("4.  Viewing the list of  last name's of all guest's");
                //مشاهده‌ی لیست نام خانوادگی همه مهمانان

                Console.WriteLine("5.  Viewing the status of the room; and the last name of the guest in the room if it's full");
                //مشاهده وضعیت اتاق از نظر پر یا خالی بودن آن. و نام خانوادگی مهمان حاضر در اتاق اگر پر است

                Console.WriteLine("6.  Checking the presence or absence of guest's in the hotel by entering their name's");
                //چک کردن حضور یا عدم حضور مهمانان در هتل با وارد کردن نام خانوادگیشان

                Console.WriteLine("7.  Checking out guest");
                //ترخیص مهمان و اضافه کردن اتاق به لیست اتاق های خالی و لیست اتاق هایی که باید تمیز بشن

                Console.WriteLine("8.  Viewing the list of room's that need to be cleaned");
                //مشاهده ی لیست اتاق هایی که باید تمیز شوند mmmmmm

                Console.WriteLine("9.  Add cleaned rooms to the clean rooms list");
                //اضاف کردن شماره اتاق ها به لیست اتاق های تمیز پس از تمیز شدن mmmmmm

                Console.WriteLine("10. Close the program");
                //پایان یافتن برنامه
                Console.WriteLine();


                int option = Int32.Parse(Console.ReadLine());

                if (option == 1)
                {
                    Console.WriteLine("Please enter guest information: ");
                    Console.WriteLine();

                    Console.Write("last name: ");
                    string LasName = Console.ReadLine();

                    Console.Write("Ten-digit national code: ");
                    string NationalCode = Console.ReadLine();

                    Console.Write("Enter the date of entry as '2024-1-16' : ");
                    string EntryDate = Console.ReadLine();

                    Console.WriteLine();
                    ERL(roomArray);
                    //نشان دادن اتاق های خالی به مهمان تا یکی رو انتخاب کنه

                    Console.WriteLine();
                    Console.Write("Please choose one: ");
                    int GuestDesiredRoom = Int32.Parse(Console.ReadLine());
                    Console.WriteLine();

                    roomArray[GuestDesiredRoom - 1] = LasName + "/" + NationalCode + "/" + EntryDate;
                    //پر کردن اتاق انتخابی مهمان با اطلاعاتش که بینشون /  قرار گرفته

                    GuestCounter++;
                    //پس از پذیرش مهمان کاونتر یکی اضاف میشه و اینجوری بعد از پذیرش هر مهمان میتونیم ببینیم چندمین مهمانمونه

                    Console.WriteLine("The " + GuestCounter + " hotel guest, was admitted in room number " + GuestDesiredRoom);
                    //چاپ میشه: چندمین مهمان هتل در اتاق شماره فلان پذیرش شد
                    Console.WriteLine("----------------------------------------------------------");
                }

                if (option == 2)
                {
                    ERL(roomArray);
                    Console.WriteLine("----------------------------------------------------------");
                }

                if (option == 3)
                {
                    FRL(roomArray);
                    Console.WriteLine("----------------------------------------------------------");
                }

                if (option == 4)
                {
                    string LastNameList = LNL(roomArray);
                    Console.WriteLine("List of all guest's last name's: ");
                    Console.Write(" " + LastNameList);
                    Console.WriteLine();
                    Console.WriteLine("----------------------------------------------------------");
                }

                if (option == 5)
                {
                    RFE(roomArray);
                    Console.WriteLine();
                    Console.WriteLine("----------------------------------------------------------");
                }

                if (option == 6)
                {
                    //گرفتن نام مهمان و چک کردن اینکه در هنل هست یا نه
                    Console.Write("Enter the last name of the guest whose you want to check his/her stay in the hotel: ");
                    string CheckingGuestLastName = Console.ReadLine();

                    string CheckingLastName = "";
                    for (int i = 0; i < roomArray.Length; i++)
                    {
                        CheckingLastName = "";
                        if (roomArray[i] != " ")
                        {
                            for (int j = 0; j < roomArray[i].Length; j++)
                            {
                                if (roomArray[i][j] != '/')
                                {
                                    CheckingLastName += roomArray[i][j];
                                }
                                if (roomArray[i][j] == '/')
                                {
                                    break;
                                }
                            }
                            if (CheckingGuestLastName == CheckingLastName)
                            {
                                Console.WriteLine("The person in question, with the last name of '" + CheckingGuestLastName + "' stays in room number: " + (i + 1));
                                Console.WriteLine();
                                Console.WriteLine("----------------------------------------------------------");
                                break;
                            }
                        }
                    }
                    if (CheckingGuestLastName != CheckingLastName)
                    {
                        Console.WriteLine("The person in question, with the last name of '" + CheckingGuestLastName + "' is not present in our hotel");
                        Console.WriteLine();
                        Console.WriteLine("----------------------------------------------------------");
                    }
                }

                if (option == 7)
                {
                    //گرفتن شماره اتاق مهمان برای ترخیصش یعنی پاک کردن اطلاعاتش از اتاق ارایه و خالی کردن اون اتاق در ارایه با قرار دادن اسپیس داخلش
                    Console.Write("Please enter guest's room number: ");
                    int roomnumber = Int32.Parse(Console.ReadLine());
                    for (int i = 0; i < roomArray.Length; i++)
                    {
                        roomArray[roomnumber - 1] = " ";
                        //اتاق رو با قرار دادن اسپیس توش خالی کردیم
                    }
                    Console.Write("Room number " + roomnumber + " is empty now.");

                    for (int i = 0; i < RoomCleanArray.Length; i++)
                    {
                        RoomCleanArray[roomnumber - 1] = "*";
                        //اتاق رو در لیست اتاق های نیازمند به نظافت قرار دادیم
                    }
                    Console.WriteLine();
                    Console.WriteLine("----------------------------------------------------------");
                }

                if (option == 8)
                {
                    Console.Write("List of room's in need of cleaning: { ");
                    for (int i = 0; i < RoomCleanArray.Length; i++)
                    {
                        if (RoomCleanArray[i] == "*")
                        {
                            Console.Write(i + 1);
                            if (i + 1 != RoomCleanArray.Length)
                            {
                                Console.Write(", ");
                            }
                        }
                    }
                    Console.WriteLine(" }");
                    Console.WriteLine();
                    Console.WriteLine("----------------------------------------------------------");
                }


                if (option == 9)
                {
                    Console.Write("Enter the number of the room that was cleaned: ");
                    int CleanedRoom = Int32.Parse(Console.ReadLine());
                    for (int i = 0; i < RoomCleanArray.Length; i++)
                    {
                        RoomCleanArray[CleanedRoom - 1] = " ";
                    }
                    Console.Write("Room number " + CleanedRoom + " is clean now.");
                    Console.WriteLine();
                    Console.WriteLine("----------------------------------------------------------");
                }


                if (option == 10)
                {
                    Console.WriteLine("End");
                    Console.WriteLine();
                    flag1 = 0;
                    //با تغییر مقدار فلگ منو دیگه نشون داده نمیشه
                    Environment.Exit(0);
                    //با این دستور برنامه پایان میابد هرچند که احتیاجی بهش نیست با همون تغییر مقدار فلگ در خط 252 برنامه بسته میشه
                }
            }
        }


        static void ERL(string[] roomArray)
        //متد برای چاپ شماره اتاق های خالی
        {
            Console.Write("Empty room List is: { ");
            for (int i = 0; i < roomArray.Length; i++)
            {
                if (roomArray[i] == " ")
                {
                    Console.Write(i + 1);
                    if (i != roomArray.Length - 1)
                    {
                        Console.Write(", ");
                    }
                }
            }
            Console.Write(" }");
            Console.WriteLine();
        }


        static void FRL(string[] roomArray)
        //متد برای چاپ شماره اتاق های پر
        {
            Console.Write("Full room List is: { ");
            for (int i = 0; i < roomArray.Length; i++)
            {
                if (roomArray[i] != " ")
                {
                    Console.Write(i + 1);
                    if (i != roomArray.Length - 1)
                    {
                        for (int j = i + 1; j < roomArray.Length; j++)
                        {
                            if (roomArray[j] != " ")
                            {
                                Console.Write(", ");
                            }
                        }
                    }
                }
            }
            Console.Write(" }");
            Console.WriteLine();
        }


        static string LNL(string[] roomArray)
        //متد برای دراوردن لیست نام خانوادگی همه مهمانان با پیمایش ارایه اتاق ها و چاپ اولین استرینگ داخلشون تا وقتی به "/" برسیم
        //روش دیگه این بود که نام خانوادگی ها رو بعد از هربار کامل شدن حروف یک نام خانوادگی بریزیم تو یکی از خونه های یک ارایه جدید و بعد ارایه جدید رو ریترن کنیم و برگردونیم تو تابع مین و با پیمایش این ارایه و چاپ کردن استرینگِ موجود توی هر خونش، نام های خانوادگی رو چاپ کنیم
        {
            string LastNameList = "";
            for (int i = 0; i < roomArray.Length; i++)
            {
                if (roomArray[i] != " ")
                {
                    for (int j = 0; j < roomArray[i].Length; j++)
                    {
                        if (roomArray[i][j] != '/')
                        {
                            LastNameList += roomArray[i][j];
                        }

                        else if (roomArray[i][j] == '/')
                        {
                            if (i != roomArray.Length - 1)
                            {
                                LastNameList += " / ";
                            }
                            break;
                        }
                    }
                }
            }
            return (LastNameList);
        }


        static void RFE(string[] roomArray)
        //متد برای چک کردن پر یا خالی بودن اتاق و چاپ کردن نام خانوادگی مهمان حاضر در اتاق در صورت پر بودن
        {
            Console.Write("Enter the number of the room you want to see if it is full or empty: ");
            int CheckRoom = Int32.Parse(Console.ReadLine());
            if (roomArray[CheckRoom - 1] == " ")
            {
                Console.WriteLine("Room number " + CheckRoom + " is empty.");
            }
            else
            {
                Console.Write("Room number " + CheckRoom + " is full and tha family of guest staying in the room is: ");
                string rgl = "";
                for (int j = 0; j < roomArray[CheckRoom - 1].Length; j++)
                {
                    if (roomArray[CheckRoom - 1][j] != '/')
                    {
                        rgl += roomArray[CheckRoom - 1][j];
                    }

                    else
                    {
                        Console.WriteLine(rgl);
                        break;
                    }
                }
            }
        }
    }
}

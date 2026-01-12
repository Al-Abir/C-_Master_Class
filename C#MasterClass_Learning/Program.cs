using C_MasterClass_Learning.Basic;
using C_MasterClass_Learning.Fundamental;
using C_MasterClass_Learning.OOP;
using C_MasterClass_Learning.Advanced;
class Program
{
    static void Main(string[] args)   // capital M
    {

        //StudentManager class থেকে একটা নতুন object তৈরি করা হয়েছে,
        //যেটার reference রাখা হয়েছে studentManagement নামের variable - এ।”
        //  StudentManager studentManagement = new StudentManager();
        // studentManagement.Run();

        //not static classs + not static metod so firstly object create
        //BankMangement bankMangement = new BankMangement();
        //bankMangement.Run2();

        // static method no need Object create
        // Fundamental.Run3();

        //  Exception_1.Run4(); // ✅ সঠিক


        Generic generic = new Generic();
        generic.Run5();

    }
}

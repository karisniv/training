using System.Linq;
using Serilog;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
namespace learn_new

{
  
   
    // class Mymark{
    //     public string subject { get; init; }//access the subject but not set the subject
    //     public int? mark { get; private set; }//access the mark but not set the mark
    //    //int?is allows null
    //     public Mymark(string _subject, int? _mark)
    //     {
    //         subject = _subject;
    //         mark = _mark;
    //     }
    // }

  //  record myMarkrec(string subject, int? mark);//compare the values
    class Program
    {
        static async Task Main(string[] args){//async is used to run the code asynchronously
        Log.Logger = new LoggerConfiguration().WriteTo.Console().WriteTo.File("logs/learn.log", rollingInterval: RollingInterval.Day).CreateLogger();
       
//List<int> myMarks=new List<int>() { 90, 80, 70, 60, 50 };
// var myMarks=new List<Mymark>();
// var engMark=new Mymark("English", 90);//creating an object of Mymark class
// myMarks.Add(engMark);
// myMarks.Add(new Mymark("Maths", 80));
// myMarks.Add(new Mymark("Science", 70));
// var chemistry=new Mymark("Chemistry", null);
// myMarks.Add(chemistry);
// var chem1=new myMarkrec("Chemistry", 65);
// var chem2=new myMarkrec("Chemistry", 65);
// if(chem1==chem2)
// {
//     Console.WriteLine("Equal");
// }

//chemistry.mark=65; inaccessible due to private set
//var highmarks=myMarks.Where(x=>x.mark >70).Select(a=>new{sub_name=a.subject,sub_mark=a.mark});//anonomous class
try{
using(var db=new AppDbContext()){
    Log.Information("Application started");
var low_marks=  db.SubMark.Where(x=>x.mark<50).Select(a=>new{sub_name = a.subject, mark_val = a.mark}).ToListAsync();
var high_marks=  db.SubMark.Where(x=>x.mark>=50).Select(a=>new{sub_name = a.subject, mark_val = a.mark}).ToListAsync();
await Task.WhenAll(low_marks, high_marks);
var low_marks_result=low_marks.Result;
var high_marks_result=high_marks.Result;
foreach(var mark in low_marks_result)
{
    Console.WriteLine($"low Score {mark.sub_name} - {mark.mark_val}");
}
}
}
// var highmarks=myMarks.Where(mark => mark >= 70).Select(y=>y+30);
// //filter
// //.Select(y=>y+30);used to add 30 to each mark in the highmarks list
// foreach (int mark in myMarks)
// {
//     Console.WriteLine($"Mark: {mark}");
// }

// foreach (int mark in highmarks)//filter
// {
//     Console.WriteLine($"High Mark: {mark}");
// }
catch(Exception ex){
    Log.Fatal($"An error occurred:{ex}");
}
}
    }
}

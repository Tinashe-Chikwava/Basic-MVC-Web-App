using Microsoft.AspNetCore.Mvc;
using StudentRegistrationMVC.Models;
using System.Collections.Generic; //This is neccessary for the using file so that it can also see the class from the other file

namespace StudentRegistrationMVC.Controllers
{
    public class StudentController: Controller //This class inherits from controller and we use it to create our own controller class we can use to show what we want on the views
    {
        private static List<Student> students = new List<Student>(); //Here the list is initated where the data will be stored
        public IActionResult Index() //Index class to show the current list of students
        {
            return View(students);
        }

        public IActionResult Create() //Create class GET which shows the web page
        {
            return View();
        }

        [HttpPost] //This is needed if the next class is going to use post to add data
        public IActionResult Create(Student student)  //Create class but in POST from to send data to the view
        {
            students.Add(student);
            return RedirectToAction("Index"); //Here it makes sure that when the button is pressed that the form is promoted again and just shows us the form that we are going to use
        }
    }
}
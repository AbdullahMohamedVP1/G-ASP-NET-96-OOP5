namespace OOP_Assignment5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Theoretical 
            #region object Copying

            // a) What happens when you assign one object variable to another object variable?
            // Both variables will refer to the same object

            // b) Does assigning one object to another create a new object? Explain
            // No it does not create a new object it only copies the reference

            // c) What is the difference between copying an object and copying its reference?
            // Copying the object creates a new object while copying the reference makes both variables point to the same object

            #endregion

            #region  Shallow Copy vs Deep Copy

            // a) What is a Shallow Copy?
            // It creates a new object but reference type members still refer to the same objects

            // b) What is a Deep Copy?
            // It creates a new object and also creates new copies of its reference type members

            // c) What happens to reference-type members when a Shallow Copy is created?
            // They still point to the same objects as the original

            // d) What happens to reference-type members when a Deep Copy is created?
            // New objects are created for the reference type members

            // e) Give one situation where Deep Copy would be safer than Shallow Copy
            // When we want to change the copied object without affecting the original

            #endregion

            #region Static Members

            // a) What is a static field, and how is it different from an instance field?
            // A static field belongs to the class while an instance field belongs to each object

            // b) What is a static method? Can a static method directly access instance members?
            // A static method belongs to the class and cannot directly access instance members

            // c) What is a static constructor, and when is it executed?
            // It is used to initialize static members and runs once before the class is used for the first time

            // d) What is a static class? Can you create an object from a static class?
            // A static class contains only static members and you cannot create an object from it

            #endregion

            #region Q4&5
            // a) What is an Extension Method?
            // It is a method that allows us to add functionality to an existing type without changing its code

            // b) What keyword must be used in the first parameter of an extension method?
            // The this keyword

            // c) Where must an extension method be declared?
            // It must be declared inside a static class

            // d) Can an extension method access private members of the class it extends?
            // No it cannot access private members directly


            // Q5 Partial Classes and Partial Methods

            // a) What is a Partial Class?
            // It is a class that can be divided into multiple files

            // b) Why would a developer split one class into multiple files?
            // To organize the code and make it easier to manage

            // c) What is a Partial Method?
            // It is a method that is declared in one part of a partial class and can be implemented in another part

            // d) What happens if a declared partial method has no implementation?
            // If it has no implementation it is removed by the compiler
            #endregion



        }
    }
}

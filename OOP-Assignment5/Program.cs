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
        }
    }
}

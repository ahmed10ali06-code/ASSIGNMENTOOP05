namespace ASSIGNMENTOOP05
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
        #region Theoretical Questions
        #region Q1
        //1-when assign one object into another object it will pass the referenece they will point to the same reference
        //2-no, both will point to the same reference
        //3-coping the object :means it will cope the reference and make a new object in the heap with the references,
        //copy the reference :both of them will point to the same reference and if one change the other one will affect 

        #endregion
        #region Q2
        //1-shallow copy: creates a new object and copies all value types fields but the reference types field still both of them point at the same reference
        //2-deep copy: creates a new object and copies all value types and reference types fields means if you change any data the other won't affected
        //3-it will point at the same reference and won't make a copy, any change will affect the other
        //4-it will make another copy of the reference,any change won't affect the other
        //5-if you won't to make a copy from another object but this ibject has a nested object in this case if you want to change the nested object it will affect both of them
        #endregion
        #region Q3
        //1-it's a field belong to the class not any nested copy,One copy shared by all objects, Accessed using class name, Created once, Exists for the lifetime of the application, Cannot access instance members directly
        //2-it's a method can be call withoutt creating an object, no static method can't access instance members
        //3-it's a constructor runs only once before any object is created
        //4-it's a class that cannot be instantiated and can't use new to create object from it and can contain only static members, no we can't create object 

        #endregion
        #region Q4
        //1- Extension Method let you add new methods to existing types without modifying the original type
        //2- keyword "this"
        //3- inside a static class
        //4-no it can't access private members
        #endregion
        #region Q5
        //1-allow you to split the definition of a class into multiple files 
        //2-to organize large classes across multiple files, to allow different team members to extend a class without modifying the original file
        //3-it's a method declaration without an implementation in the class
        //4-if you didn't call it the compiler remove it 
        #endregion
        #endregion
    }
}

using System.ComponentModel;
using System.Security.Principal;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment1_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            /*DeliveryAddress is a struct, which is a value type,When we copy it a new independent copy is created.
            Modifying the copy does not affect the original variable.*/
            //b) What happens when a Customer variable is copied into another variable and one variable modifies the object
            /*Customer is a class, which is a reference type.When we copy it, both variables refer to the same object in memory.
            Therefore, modifying the object's properties through one variable affects the other.*/
            #endregion
            #region Question 2
            //a) Identify at least three problems with this design from an encapsulation perspective.
            //1.All fields are public, so anyone can access and modify them directly.
            //2.There is no validation to prevent invalid values, such as negative weight.
            //3.There is no control over how data is modified.
            //b) How can private fields and public properties improve this design?
            //1.Make fields private to prevent direct external access.
            //2.Create public properties to control reading and modifying values.
            //3.Add validation inside setters to reject invalid values.
            #endregion
            #region Question 1
            /*Create one DeliveryAddress value, copy it into a second variable, modify the copy, and print both values to prove that
            the original did not change.*/
            //DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir Street", 123);
            //DeliveryAddress address2 = address1;
            //address2.BuildingNumber = 456;
            //Console.WriteLine(address1.GetFullAddress());
            //Console.WriteLine(address2.GetFullAddress());
            #endregion
        }
    }
}


using PO.Dal;
using PO.Models;

namespace PO.UI;

internal class Program
{
    static void Main(string[] args)
    {
        CustomerCrudOperations customerCurd = new CustomerCrudOperations();
        EmployeeCrudOperations employeeCurd = new EmployeeCrudOperations();
        CategoryCrudOperations categoryCurd = new CategoryCrudOperations();
        ProductCrudOperations productCurd = new ProductCrudOperations();


        Console.WriteLine("\n========== CUSTOMERS ==========");

        // 1. GET ALL CUSTOMERS

        var customers = customerCurd.GetAllCustomers();

        foreach (var customer in customers)
        {
            Console.WriteLine($"Customer Id {customer.CustomerId}, Contact Name is {customer.ContactName} lives in city {customer.City}!");
        }

        Console.WriteLine();

        // 2. GET CUSTOMER DETAILS

        var customerDetail = customerCurd.GetCustomerDetails(3);

        if (customerDetail != null)
        {
            Console.WriteLine($"Customer Id {customerDetail.CustomerId}, Contact Name is {customerDetail.ContactName} lives in city {customerDetail.City}!");
        }

        // 3. INSERT CUSTOMER

        //Console.WriteLine("\nInsert New Customer");

        //Customer cust1 = new Customer()
        //{
        //    ContactName = "Amitabh Bachan",
        //    City = "Mumbai"
        //};

        //int insertCustomerResult = customerCurd.InsertCustomer(cust1);

        //if (insertCustomerResult > 0)
        //{
        //    Console.WriteLine("Customer inserted successfully!");
        //}
        //else
        //{
        //    Console.WriteLine("Customer insertion failed!");
        //}

        // 4. UPDATE CUSTOMER

        //Console.WriteLine("\nModify Customer Information!");

        //Customer cust2 = new Customer()
        //{
        //    CustomerId = 3,
        //    ContactName = "John Mark",
        //    City = "Delhi"
        //};

        //int updateCustomerResult = customerCurd.UpdateCustomer(cust2);

        //if (updateCustomerResult > 0)
        //{
        //    Console.WriteLine("Customer Update Successful!");
        //}
        //else
        //{
        //    Console.WriteLine("Customer Update unsuccessful!");
        //}

        // 5. DELETE CUSTOMER

        //int customerId = 7;

        //int deleteCustomerResult = customerCurd.DeleteCustomer(customerId);

        //if (deleteCustomerResult > 0)
        //{
        //    Console.WriteLine("Customer deleted successfully!");
        //}
        //else
        //{
        //    Console.WriteLine("Customer deletion failed!");
        //}


        Console.WriteLine("\n========== EMPLOYEES ==========");

        // 1. GET ALL EMPLOYEES

        var employees = employeeCurd.GetAllEmployees();

        foreach (var employee in employees)
        {
            Console.WriteLine($"Employee Id {employee.EmployeeId}, Employee Name is {employee.EmployeeName} lives in city {employee.City}!");
        }

        Console.WriteLine();

        // 2. GET EMPLOYEE DETAILS

        var employeeDetail = employeeCurd.GetEmployeeDetails(1);

        if (employeeDetail != null)
        {
            Console.WriteLine($"Employee Id {employeeDetail.EmployeeId}, Employee Name is {employeeDetail.EmployeeName} lives in city {employeeDetail.City}!");
        }

        // 3. INSERT EMPLOYEE

        //Console.WriteLine("\nInsert New Employee");

        //Employee emp1 = new Employee()
        //{
        //    EmployeeName = "Kiran",
        //    City = "Hyderabad"
        //};

        //int insertEmployeeResult = employeeCurd.InsertEmployee(emp1);

        //if (insertEmployeeResult > 0)
        //{
        //    Console.WriteLine("Employee inserted successfully!");
        //}
        //else
        //{
        //    Console.WriteLine("Employee insertion failed!");
        //}

        // 4. UPDATE EMPLOYEE

        //Console.WriteLine("\nModify Employee Information!");

        //Employee emp2 = new Employee()
        //{
        //    EmployeeId = 1,
        //    EmployeeName = "Kiran Kumar",
        //    City = "Chennai"
        //};

        //int updateEmployeeResult = employeeCurd.UpdateEmployee(emp2);

        //if (updateEmployeeResult > 0)
        //{
        //    Console.WriteLine("Employee Update Successful!");
        //}
        //else
        //{
        //    Console.WriteLine("Employee Update unsuccessful!");
        //}

        // 5. DELETE EMPLOYEE

        //int employeeId = 4;

        //int deleteEmployeeResult = employeeCurd.DeleteEmployee(employeeId);

        //if (deleteEmployeeResult > 0)
        //{
        //    Console.WriteLine("Employee deleted successfully!");
        //}
        //else
        //{
        //    Console.WriteLine("Employee deletion failed!");
        //}

        Console.WriteLine("\n========== CATEGORIES ==========");

        // 1. GET ALL CATEGORIES

        var categories = categoryCurd.GetAllCategories();

        foreach (var category in categories)
        {
            Console.WriteLine($"Category Id {category.CategoryId}, Category Name is {category.CategoryName}!");
        }

        Console.WriteLine();

        // 2. GET CATEGORY DETAILS

        var categoryDetail = categoryCurd.GetCategoryDetails(1);

        if (categoryDetail != null)
        {
            Console.WriteLine($"Category Id {categoryDetail.CategoryId}, Category Name is {categoryDetail.CategoryName}!");
        }

        // 3. INSERT CATEGORY

        //Console.WriteLine("\nInsert New Category");

        //Category cat1 = new Category()
        //{
        //    CategoryName = "Sports"
        //};

        //int insertCategoryResult = categoryCurd.InsertCategory(cat1);

        //if (insertCategoryResult > 0)
        //{
        //    Console.WriteLine("Category inserted successfully!");
        //}
        //else
        //{
        //    Console.WriteLine("Category insertion failed!");
        //}

        // 4. UPDATE CATEGORY

        //Console.WriteLine("\nModify Category Information!");

        //Category cat2 = new Category()
        //{
        //    CategoryId = 2,
        //    CategoryName = "Fashion"
        //};

        //int updateCategoryResult = categoryCurd.UpdateCategory(cat2);

        //if (updateCategoryResult > 0)
        //{
        //    Console.WriteLine("Category Update Successful!");
        //}
        //else
        //{
        //    Console.WriteLine("Category Update unsuccessful!");
        //}

        // 5. DELETE CATEGORY

        //int categoryId = 4;

        //int deleteCategoryResult = categoryCurd.DeleteCategory(categoryId);

        //if (deleteCategoryResult > 0)
        //{
        //    Console.WriteLine("Category deleted successfully!");
        //}
        //else
        //{
        //    Console.WriteLine("Category deletion failed!");
        //}



        Console.WriteLine("\n========== PRODUCTS ==========");

        // 1. GET ALL PRODUCTS

        var products = productCurd.GetAllProducts();

        foreach (var product in products)
        {
            Console.WriteLine($"Product Id {product.ProductId}, Product Name is {product.ProductName}, Price is {product.Price}, Category Id is {product.CategoryId}!");
        }

        Console.WriteLine();

        // 2. GET PRODUCT DETAILS

        var productDetail = productCurd.GetProductDetails(1);

        if (productDetail != null)
        {
            Console.WriteLine($"Product Id {productDetail.ProductId}, Product Name is {productDetail.ProductName}, Price is {productDetail.Price}, Category Id is {productDetail.CategoryId}!");
        }

        // 3. INSERT PRODUCT

        //Console.WriteLine("\nInsert New Product");

        //Product prod1 = new Product()
        //{
        //    ProductName = "Keyboard",
        //    Price = 1500,
        //    CategoryId = 1
        //};

        //int insertProductResult = productCurd.InsertProduct(prod1);

        //if (insertProductResult > 0)
        //{
        //    Console.WriteLine("Product inserted successfully!");
        //}
        //else
        //{
        //    Console.WriteLine("Product insertion failed!");
        //}

        // 4. UPDATE PRODUCT

        //Console.WriteLine("\nModify Product Information!");

        //Product prod2 = new Product()
        //{
        //    ProductId = 1,
        //    ProductName = "Gaming Laptop",
        //    Price = 75000,
        //    CategoryId = 1
        //};

        //int updateProductResult = productCurd.UpdateProduct(prod2);

        //if (updateProductResult > 0)
        //{
        //    Console.WriteLine("Product Update Successful!");
        //}
        //else
        //{
        //    Console.WriteLine("Product Update unsuccessful!");
        //}

        // 5. DELETE PRODUCT

        //int productId = 5;

        //int deleteProductResult = productCurd.DeleteProduct(productId);

        //if (deleteProductResult > 0)
        //{
        //    Console.WriteLine("Product deleted successfully!");
        //}
        //else
        //{
        //    Console.WriteLine("Product deletion failed!");
        //}
    }
}

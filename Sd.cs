using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_Project_113.utility
{
    public class Sd
    {
        //SP ICoverType
        public const string SP_GetCoverTypes = "SP_GetCoverTypes";
        public const string SP_GetAllCoverTypes = "GetAllCoverTypes";
        public const string SP_CreateCoverTypes = "CreateCoverTypes";
        public const string SP_UpdateCoverTypes = "SP_UpdateCoverTypes";
        public const string SP_DeleteCoverTypes = "DeleteCoverTypes";
        //public static string SP_GETCoverType { get; set; }
        // Roles (Fixed)
        public const string Role_Admin = "Admin";
        public const string Role_Employee = "Employee";
        public const string Role_Company = "Company";
        public const string Role_Individual = "Individual";
        //Session Cart Count
        public const string Ss_CountSessionCount = "CartCountSession";
        //order status
        public const string OrderStatusPending = "Pending";
        public const string OrderStatusApproved = "Approved";
        public const string OrderStatusInProgress = "Processing";
        public const string OrderStatusShipped = "Shipped";
        public const string OrderStatusCancelled = "Cancelled";
        public const string OrderStatusRefunded = "Refunded";

        //Payment status
        public const string PaymentStatusPending = "Pending";
        public const string PaymentStatusApproved = "Approved";
        public const string PaymentStatusDelayPayment = "PaymentStatusDelay";
        public const string PaymentStatusRejected = "Rejected";

        public static double GetPriceBasedOnQuantity(double quantity, double price, double price50, double
price100)
        {
            if (quantity < 50)
                return price;
            else if (quantity < 100)
                return price50;
            else
                return price100;
        }
        // <p>hello</p>
        public static string ConvertToRawHtml(string source)
        {
            char[] array = new char[source.Length];
            int arrayIndex = 0;
            bool inside = false;
            for (int i = 0; i < source.Length; i++)
            {
                char let = source[i]; // <p>
                if (let == '<')
                {
                    inside = true;
                    continue;
                }
                if (let == '>')
                {
                    inside = false;
                    continue;
                }
                if (!inside)
                {
                    array[arrayIndex] = let; // hello
                    arrayIndex++;
                }
            }
            return new string(array, 0, arrayIndex);
        }


    }
}

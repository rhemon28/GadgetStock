using System;

namespace GadgetStock
{
    // Custom exception (Exception থেকে ইনহেরিট)
    public class InsufficientStockException : Exception
    {
        public int Available { get; private set; }
        public int Requested { get; private set; }

        public InsufficientStockException(int available, int requested)
            : base("Not enough stock. Available: " + available + ", requested: " + requested)
        {
            Available = available;
            Requested = requested;
        }
    }
}
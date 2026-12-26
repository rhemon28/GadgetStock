using System;

namespace GadgetStock
{
    // নিজের তৈরি exception: Exception ক্লাস থেকে ইনহেরিট করেছে
    public class InsufficientStockException : Exception
    {
        private int _available;   // স্টকে কয়টা আছে
        private int _requested;   // কয়টা চাওয়া হয়েছে

        // শুধু পড়া যায়, মান বসে constructor থেকে
        public int Available
        {
            get { return _available; }
        }

        public int Requested
        {
            get { return _requested; }
        }

        // base(...) দিয়ে বাবা-ক্লাস Exception-কে ভুলের বার্তা পাঠানো হচ্ছে
        public InsufficientStockException(int available, int requested)
            : base("Not enough stock. Available: " + available + ", requested: " + requested)
        {
            _available = available;
            _requested = requested;
        }
    }
}
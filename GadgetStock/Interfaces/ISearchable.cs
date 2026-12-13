using System.Collections.Generic;

namespace GadgetStock
{
    // দ্বিতীয় ইন্টারফেস: একটা ক্লাস একাধিক ইন্টারফেস ইমপ্লিমেন্ট করতে পারবে
    public interface ISearchable<T>
    {
        List<T> Search(string keyword);
    }
}
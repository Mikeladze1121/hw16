
public delegate bool MyCondition<T>(T item);

public class SimpleLinq
{
    //1. Where romelic gafiltravs sias.
    public static List<T> Where<T>(List<T> list, MyCondition<T> check)
    {
        List<T> res = new List<T>();
        foreach (var item in list)
        {
            if (check(item) == true)
            {
                res.Add(item);
            }
        }
        return res;
    }
    
    //2.ordeby - daalagebs ricxvebs zrdadobit
    public static List<int> OrderBy(List<int> list)
    {
        List<int> res = new List<int>(list); // axal siashi gadavwer rom pirveli sia ar gavafuwo
        
        //bubble sort
        for (int i = 0; i < res.Count; i++)
        {
            for (int j = i + 1; j < res.Count; j++)
            {
                if (res[i] > res[j]) //tu wina metia momdevnoze
                {
                    int temp = res[i];
                    res[i] = res[j];
                    res[j] = temp; // adgilebs vucvlit
                }
            }
        }
        return res;
    }
    //3.First, romelic daabrunebs pirvels da tu carielia mashin errors.
    public static T First<T>(List<T> list)
    {
        if (list.Count == 0)
        {
            throw new Exception("Empty list");
        }
        return list[0];
    }
    
    //4.FirstOrDefault - abrunebs pirvels, tu carielia abrunebs 0-s an null-s.
    public static T FirstOrDefault<T>(List<T> list)
    {
        if (list.Count == 0)
        {
            return default(T);
        }
        return list[0];
    }
    
    //5. Single - edzebs ert elements, tu bevri an carielia mashin errorze gadis.
    public static T Single<T>(List<T> list, MyCondition<T> check)
    {
        T found = default(T);
        int counter = 0;

        foreach (var item in list)
        {
            if (check(item) == true)
            {
                found = item;
                counter++; // ვითვლით რამდენი ვიპოვეთ
            }
        }

        if (counter == 0) throw new Exception("List Empty");
        if (counter > 1) throw new Exception("1-ze meti elementi");

        return found;
    }

    //6.SingleOrDefault - tu bevria errori tu carieli mashin default
    public static T SingleOrDefault<T>(List<T> list, MyCondition<T> check)
    {
        T found = default(T);
        int counter = 0;

        foreach (var item in list)
        {
            if (check(item) == true)
            {
                found = item;
                counter++;
            }
        }

        if (counter > 1) throw new Exception("1-ze meti elementi");
        return found; 
    }

    //7.Any-amowmebs aris tu ara 1 aseti elemenmti mainc
    public static bool Any<T>(List<T> list, MyCondition<T> check)
    {
        foreach (var item in list)
        {
            if (check(item) == true)
            {
                return true; 
            }
        }
        return false; 
    }

    //8.All - yvela unda akmayofilebdes pirobas
    public static bool All<T>(List<T> list, MyCondition<T> check)
    {
        foreach (var item in list)
        {
            if (check(item) == false)
            {
                return false;
            }
        }
        return true;
    }

    //9.Count - daitvlis ramdeni daakmayofilebs pirobas
    public static int Count<T>(List<T> list, MyCondition<T> check)
    {
        int count = 0;
        foreach (var item in list)
        {
            if (check(item) == true)
            {
                count++;
            }
        }
        return count;
    }

    //10.Distinct - datovbebs mxolod unikalurebs
    public static List<T> Distinct<T>(List<T> list)
    {
        List<T> uniqueList = new List<T>();
        
        foreach (var item in list)
        {
            if (uniqueList.Contains(item) == false)
            {
                uniqueList.Add(item); 
            }
        }
        return uniqueList;
    }
    
}

public class Program
{
    public static void Main()
    {
        List<int> nums = new List<int> {1,4,3,10,4,-5,6};
        Console.WriteLine("Original list: " + string.Join(", ", nums));
        Console.WriteLine("---------------------------------------------");

        //Where
        List<int> bigNums = SimpleLinq.Where(nums, x => x > 3);
        Console.WriteLine("1. Where (greater than 3): " + string.Join(", ", bigNums));

        //OrderBy
        List<int> sortedNums = SimpleLinq.OrderBy(nums);
        Console.WriteLine("2. OrderBy (Ascending): " + string.Join(", ", sortedNums));

        //First
        int firstElement = SimpleLinq.First(nums);
        Console.WriteLine("3. First: " + firstElement);

        //FirstOrDefault
        int firstOrDefaultElement = SimpleLinq.FirstOrDefault(nums);
        Console.WriteLine("4. FirstOrDefault: " + firstOrDefaultElement);

        //Single
        int singleElement = SimpleLinq.Single(nums, x => x == 6);
        Console.WriteLine("5. Single (the only 6): " + singleElement);

        //SingleOrDefault
        int singleOrDefaultElement = SimpleLinq.SingleOrDefault(nums, x => x == 10);
        Console.WriteLine("6. SingleOrDefault (10 doesn't exist): " + singleOrDefaultElement);

        //Any
        bool hasTen = SimpleLinq.Any(nums, x => x == 10);
        Console.WriteLine("7. Any (is there a 10?): " + hasTen);

        //All
        bool allPositive = SimpleLinq.All(nums, x => x > 0);
        Console.WriteLine("8. All (are all > 0?): " + allPositive);

        //Count
        int countOfFours = SimpleLinq.Count(nums, x => x == 4);
        Console.WriteLine("9. Count (how many 4s?): " + countOfFours);

        //Distinct
        List<int> uniques = SimpleLinq.Distinct(nums);
        Console.WriteLine("10. Distinct (uniques only): " + string.Join(", ", uniques));
    }
}
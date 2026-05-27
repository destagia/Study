int[] numbers = [3, 4, 7, 2, -3, 1, 4, 2];
const int K = 7;

int s = 0;
var map = new Dictionary<int, int>
{
    [0] = 1
};

// (例) 累積和[3] - 累積和[1] = 配列[2]から配列[3]までの部分和
// [定式化] 配列[i]から配列[j]までの部分和 = 累積和[j] - 累積和[i - 1] (i < j)

// K = 

int kCount = 0;
foreach (var num in numbers)
{
    // 累積和
    s += num;
    
    if (map.TryGetValue(s - K, out var count))
    {
        kCount += count;
    }

    // 累積和の出現回数を記録する
    map[s] = map.GetValueOrDefault(s, 0) + 1;
}

Console.WriteLine(kCount);
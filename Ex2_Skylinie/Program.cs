int[] heights = [0, 5, 0, 0, 2];

int[] results = new int[heights.Length];

for (int i = 0; i < heights.Length; i++)
{
    results[i] = heights[i];
}
    
// Calculate left-hand light
for (int i = 1; i < heights.Length; i++) {
    var prevHeight = results[i - 1] - 1;
    var height = results[i];
    var skyline = int.Max(prevHeight, height);
    results[i] = skyline;
}

// Calculate right-hand light
for (int i = heights.Length - 2; i >= 0; i--) {
    var prevHeight = results[i + 1] - 1;
    var height = results[i];
    var skyline = int.Max(prevHeight, height);
    results[i] = skyline;
}

Console.WriteLine(string.Join(", ", results));


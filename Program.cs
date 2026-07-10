//*****************************************************************************
//** 3534. Path Existence Queries in a Graph II                     leetcode **
//*****************************************************************************

/**
 * Note: The returned array must be malloced, assume caller calls free().
 */
typedef struct
{
    int value;
    int index;
} Pair;

static int cmpPair(const void *a, const void *b)
{
    Pair *pa = (Pair *)a;
    Pair *pb = (Pair *)b;

    if (pa->value != pb->value)
    {
        return pa->value - pb->value;
    }

    return pa->index - pb->index;
}

int* pathExistenceQueries(
    int n,
    int* nums,
    int numsSize,
    int maxDiff,
    int** queries,
    int queriesSize,
    int* queriesColSize,
    int* returnSize
) 
{
    int i;
    int j;
    int q;
    int LOG = 18;

    while ((1 << LOG) <= n)
    {
        LOG++;
    }

    Pair *arr = (Pair *)malloc(sizeof(Pair) * n);
    int *pos = (int *)malloc(sizeof(int) * n);
    int *component = (int *)malloc(sizeof(int) * n);
    int *reach = (int *)malloc(sizeof(int) * n);
    int **up = (int **)malloc(sizeof(int *) * LOG);
    int *answer = (int *)malloc(sizeof(int) * queriesSize);

    for (i = 0; i < LOG; i++)
    {
        up[i] = (int *)malloc(sizeof(int) * n);
    }

    for (i = 0; i < n; i++)
    {
        arr[i].value = nums[i];
        arr[i].index = i;
    }

    qsort(arr, n, sizeof(Pair), cmpPair);

    for (i = 0; i < n; i++)
    {
        pos[arr[i].index] = i;
    }

    component[0] = 0;

    for (i = 1; i < n; i++)
    {
        if (arr[i].value - arr[i - 1].value <= maxDiff)
        {
            component[i] = component[i - 1];
        }
        else
        {
            component[i] = component[i - 1] + 1;
        }
    }

    j = 0;

    for (i = 0; i < n; i++)
    {
        if (j < i)
        {
            j = i;
        }

        while (j + 1 < n && arr[j + 1].value - arr[i].value <= maxDiff)
        {
            j++;
        }

        reach[i] = j;
        up[0][i] = j;
    }

    for (i = 1; i < LOG; i++)
    {
        for (j = 0; j < n; j++)
        {
            up[i][j] = up[i - 1][up[i - 1][j]];
        }
    }

    for (q = 0; q < queriesSize; q++)
    {
        int left = pos[queries[q][0]];
        int right = pos[queries[q][1]];

        if (left == right)
        {
            answer[q] = 0;
            continue;
        }

        if (left > right)
        {
            int temp = left;
            left = right;
            right = temp;
        }

        if (component[left] != component[right])
        {
            answer[q] = -1;
            continue;
        }

        int cur = left;
        int dist = 0;

        for (i = LOG - 1; i >= 0; i--)
        {
            if (up[i][cur] < right)
            {
                cur = up[i][cur];
                dist += (1 << i);
            }
        }

        answer[q] = dist + 1;
    }

    for (i = 0; i < LOG; i++)
    {
        free(up[i]);
    }

    free(up);
    free(arr);
    free(pos);
    free(component);
    free(reach);

    *returnSize = queriesSize;
    return answer;
}
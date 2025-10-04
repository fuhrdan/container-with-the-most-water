//*****************************************************************************
//** 11. Container With Most Water                                  leetcode **
//*****************************************************************************
//** We seek two walls to hold the sea,                                      **
//** The widest span yields victory.                                         **
//** Shift the smaller, chase the height,                                    **
//** Till max is found, the answer’s right.                                  **
//*****************************************************************************


int maxArea(int* height, int heightSize) {
    int left = 0;
    int right = heightSize - 1;
    int maxArea = 0;

    while (left < right)
    {
        int currentHeight = height[left] < height[right] ? height[left] : height[right];
        int currentArea = currentHeight * (right - left);

        if (currentArea > maxArea)
        {
            maxArea = currentArea;
        }

        if (height[left] < height[right])
        {
            left++;
        }
        else
        {
            right--;
        }
    }

    return maxArea;
}
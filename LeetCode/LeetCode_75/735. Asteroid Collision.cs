public class Solution {
    public int[] AsteroidCollision(int[] asteroids) {
        int[] stack = new int[asteroids.Length];
        int top = 0;
        for(int i = 0; i < asteroids.Length; i++){
            bool survived = true;
            if(asteroids[i] < 0){
                while(top > 0 && stack[top - 1] > 0){
                    if(stack[top - 1] < asteroids[i] * -1){
                        top--;
                    }
                    else if(stack[top - 1] > asteroids[i] * -1){
                        survived = false;
                        break;
                    }
                    else{
                        top--;
                        survived = false;
                        break;
                    }
                }
            }
            if(survived)
                stack[top++] = asteroids[i];
        }

        Array.Resize(ref stack, top);
        return stack;
    }
}
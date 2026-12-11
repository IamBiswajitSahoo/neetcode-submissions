public class MinStack {

    // We create a stack using List and hold a Tuple for each element, with the value and the current minimum at the point the value is pushed. That gives us 0(1) retrieval of minimums already stacked in the right order.

    private List<Tuple<int, int>> _stack;

    public MinStack() {
        _stack = new List<Tuple<int, int>>();
    }
    
    public void Push(int val) {

        if (_stack.Count > 0)
        {
            int currMin = Math.Min(val, _stack[^1].Item2);
            _stack.Add(new (val, currMin));
        }
        else
        {
            _stack.Add(new (val, val));
        }

    }
    
    public void Pop() {
        if (_stack.Count > 0)
            _stack.RemoveAt(_stack.Count - 1);
    }
    
    public int Top() {
        if (_stack.Count > 0)
        {
            return _stack[^1].Item1;
        }

        return -1;
    }
    
    public int GetMin() {

        if (_stack.Count > 0)
        {
            return _stack[^1].Item2;
        }

        return -1;
    }
}

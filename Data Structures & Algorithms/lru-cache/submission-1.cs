public class LRUCache {
    private int cap;
    private Dictionary<int, LinkedListNode<(int key, int val)>> cache;
    private LinkedList<(int key, int val)> order;
    
    public LRUCache(int capacity) {
        cap = capacity;
        cache = new Dictionary<int, LinkedListNode<(int key, int val)>>();
        order = new LinkedList<(int key, int val)>();
    }
    
    public int Get(int key) {
        if (!cache.TryGetValue(key, out LinkedListNode<(int key, int val)> node)) {
            return -1;
        }

        order.Remove(node);
        order.AddLast(node);
        return node.Value.val;
    }
    
    public void Put(int key, int value) {
        if (cache.TryGetValue(key, out LinkedListNode<(int key, int val)> node)) {
            order.Remove(node);
            node.Value = (key, value);
            order.AddLast(node);
        }
        else {
            if (cache.Count == cap) {
                var lru = order.First.Value;
                order.RemoveFirst();
                cache.Remove(lru.key);
            }

            var newNode = new LinkedListNode<(int key, int val)>((key, value));
            order.AddLast(newNode);
            cache[key] = newNode;
        }
    }
}

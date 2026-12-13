public class LRUCache {
    private int cap;
    private Dictionary<int, Node> cache;
    private Node left;
    private Node right;

    public LRUCache(int capacity) {
        cap = capacity;
        cache = new Dictionary<int, Node>();
        left = new Node(0, 0);
        right = new Node(0, 0);
        left.Next = right;
        right.Prev = left;
    }
    
    public int Get(int key) {
        if (cache.TryGetValue(key, out Node node)) {
            Remove(node);
            Insert(node);
            return node.Val;
        }
        return -1;
    }
    
    public void Put(int key, int value) {
        if (cache.TryGetValue(key, out Node node)) {
            Remove(node);
        }

        Node newNode = new Node(key, value);
        cache[key] = newNode;
        Insert(newNode);

        if (cache.Count > cap) {
            Node lru = left.Next;
            Remove(lru);
            cache.Remove(lru.Key);
        }
    }

    private void Remove(Node node) {
        Node prev = node.Prev;
        Node nxt = node.Next;
        prev.Next = nxt;
        nxt.Prev = prev;
    }

    private void Insert(Node node) {
        Node prev = right.Prev;
        Node nxt = right;
        prev.Next = node;
        nxt.Prev = node;
        node.Prev = prev;
        node.Next = nxt;
    }
}

public class Node {

    public Node(int key, int val) {
        Key = key;
        Val = val;
        Prev = null;
        Next = null;
    }

    public int Key { get; set; }
    public int Val { get; set; }
    public Node Prev { get; set; }
    public Node Next { get; set; }
}

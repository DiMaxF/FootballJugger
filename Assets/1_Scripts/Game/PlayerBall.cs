using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBall : MonoBehaviour
{
    private Rigidbody2D _rigidbody2D;
    private SpriteRenderer _spriteRenderer;
    private CircleCollider2D _collider;
    public Rigidbody2D Rigidbody2D => _rigidbody2D;

    [SerializeField] private GameData data;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        Init();

    }

    public void Init()
    {
        _spriteRenderer.sprite = data.SelectedBall().sprite;
        if (gameObject.GetComponent<CircleCollider2D>() != null) Destroy(gameObject.GetComponent<CircleCollider2D>());
        _collider = gameObject.AddComponent<CircleCollider2D>();
        _rigidbody2D.mass = data.SelectedBall().mass;
        _collider.sharedMaterial = data.SelectedBall().material;
    }
}

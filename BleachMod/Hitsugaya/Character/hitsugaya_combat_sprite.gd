extends AnimatedSprite2D

func _ready() -> void:
    animation_finished.connect(_return_to_idle)
    play(&"idle")

func _return_to_idle() -> void:
    # 死亡時は最終フレームを維持する。
    if animation in [&"attack", &"block", &"hurt"]:
        play(&"idle")

func _process(_delta: float) -> void:
    if not is_playing() and animation != &"die":
        _return_to_idle()

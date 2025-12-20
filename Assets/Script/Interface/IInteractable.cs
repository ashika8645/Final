using UnityEngine;

public interface IInteractable
{
    // Logic thực hiện khi Player nhấn nút tương tác
    void Interact(GameObject player);

    // Chuỗi text hiển thị trên UI khi đến gần
    string GetInteractionPrompt();
}

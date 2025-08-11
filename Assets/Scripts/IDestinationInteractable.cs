using System.Collections.Generic;

public interface IDestinationInteractable
{
    public void Interact();
    public void AddSelf(List<IDestinationInteractable> interactables);
    public void RemoveSelf(List<IDestinationInteractable> interactables);
}

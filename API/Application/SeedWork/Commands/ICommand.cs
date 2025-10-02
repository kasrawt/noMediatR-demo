namespace API.Application.SeedWork.Commands;

public interface ICommand { }

public interface ICommand<out TResult> { }
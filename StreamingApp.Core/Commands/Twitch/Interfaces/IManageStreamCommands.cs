using StreamingApp.Domain.Entities.Dtos;

namespace StreamingApp.Core.Commands.Twitch.Interfaces;

public interface IManageStreamCommands
{
    Task Execute(MessageDto messageDto);
}
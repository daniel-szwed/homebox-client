using Arbresoft.Homebox.Client.Domain;
using Arbresoft.Homebox.Client.Domain.Repositories;

namespace Arbresoft.Homebox.Client.Application.Specifications;

public record GetSettingByKeySpecification(string Key) : Specification<Setting>(
    setting => setting.Key == Key, null, null, null, null, null);
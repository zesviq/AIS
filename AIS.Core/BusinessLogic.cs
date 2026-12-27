namespace AIS.Core;
using AIS.Core.Contracts;

public class BusinessLogic : IDisposable {

    /// <summary>
    /// Единая точка доступа к репозиториям и сохранению изменений.
    /// </summary>
    private readonly IUnitOfWork unitOfWork;

    /// <summary>
    /// Возвращает список всех паспортов из базы данных.
    /// </summary>
    /// <returns>Список паспортов</returns>
    public List<Passport> GetPassports()
    {
        return unitOfWork.Passports.ReadAll().ToList();
    }

    /// <summary>
    /// Возвращает паспорт по его уникальному идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор паспорта</param>
    /// <returns>Экземпляр паспорта или null, если не найден</returns>
    public Passport? GetPassport(int id)
    {
        return unitOfWork.Passports.ReadById(id);
    }

    /// <summary>
    /// Создает новый паспорт и сохраняет его через UnitOfWork. ID присваивается базой данных.
    /// </summary>
    /// <param name="passport">Экземпляр паспорта</param>
    /// <returns></returns>
    public Passport CreatePassport(Passport passport)
    {
        unitOfWork.Passports.Add(passport);
        unitOfWork.SaveChanges();
        return passport;
    }

    /// <summary>
    /// Удаляет паспорт и связанные с ним визы одной операцией UnitOfWork.
    /// </summary>
    /// <param name="id">Уникальный идентификатор паспорта</param>
    /// <returns></returns>
    public bool DeletePassport(int id)
    {
        var passport = unitOfWork.Passports.ReadById(id);

        if (passport == null)
            return false;

        foreach (var visa in unitOfWork.Visas.GetByPassportId(id))
            unitOfWork.Visas.Delete(visa);

        unitOfWork.Passports.Delete(passport);
        unitOfWork.SaveChanges();

        return true;
    }

    /// <summary>
    /// Обновляет паспорт в базе данных.
    /// </summary>
    /// <param name="id">Уникальный идентификатор паспорта в базе данных</param>
    /// <param name="updatedPassport">Новые данные паспорта.</param>
    /// <returns>Экземпляр паспорта из списка со своим ID в случае, если он существует. Иначе Null.</returns>
    public Passport? UpdatePassport(int id, Passport updatedPassport)
    {
        var existingPassport = unitOfWork.Passports.ReadById(id);

        if (existingPassport == null)
            return null;

        updatedPassport.Id = id;
        unitOfWork.Passports.Update(updatedPassport);
        unitOfWork.SaveChanges();

        return updatedPassport;
    }

    /// <summary>
    /// Группирует паспорта по национальности.
    /// </summary>
    /// <returns>Словарь, где ключ - национальность, а значение - список паспортов с этой национальностью.</returns>
    public Dictionary<string, List<Passport>> GroupPassportsByNationality()
    {
        return unitOfWork.Passports.ReadAll()
            .GroupBy(passport => passport.Nationality)
            .ToDictionary(group => group.Key, group => group.ToList());
    }

    // Работа с визами

    /// <summary>
    /// Создает новую визу и сохраняет её через UnitOfWork.
    /// </summary>
    /// <param name="visa">Экземпляр визы</param>
    /// <returns>Экземпляр визы с присвоенным ID</returns>
    public Visa CreateVisa(Visa visa)
    {
        unitOfWork.Visas.Add(visa);
        unitOfWork.SaveChanges();
        return visa;
    }

    /// <summary>
    /// Удаляет визу из базы данных по её уникальному идентификатору.
    /// </summary>
    /// <param name="visa_id">Уникальный идентификатор визы</param>
    /// <returns>true, если виза найдена и удалена; иначе false</returns>
    public bool DeleteVisa(int visa_id)
    {
        var visa = unitOfWork.Visas.ReadById(visa_id);

        if (visa == null)
            return false;

        unitOfWork.Visas.Delete(visa);
        unitOfWork.SaveChanges();
        return true;
    }

    /// <summary>
    /// Обновляет визу в базе данных.
    /// </summary>
    /// <param name="visa_id">Уникальный идентификатор визы</param>
    /// <param name="new_visa_state">Экземпляр визы, который будет вставлен заместо старого</param>
    /// <returns>Экземпляр визы из списка со своим ID в случае, если он существует. Иначе null.</returns>
    public Visa? UpdateVisa(int visa_id, Visa new_visa_state)
    {
        var existingVisa = unitOfWork.Visas.ReadById(visa_id);

        if (existingVisa == null)
            return null;

        new_visa_state.Id = visa_id;
        unitOfWork.Visas.Update(new_visa_state);
        unitOfWork.SaveChanges();

        return new_visa_state;
    }

    /// <summary>
    /// Возвращает визу по её уникальному идентификатору.
    /// </summary>
    /// <param name="visa_id">Уникальный идентификатор визы</param>
    /// <returns>Экземпляр визы или null, если не найден</returns>
    public Visa? GetVisa(int visa_id)
    {
        return unitOfWork.Visas.ReadById(visa_id);
    }

    /// <summary>
    /// Возвращает список всех виз, привязанных к указанному паспорту.
    /// </summary>
    /// <param name="passport_id">Уникальный идентификатор паспорта</param>
    /// <returns>Список виз для данного паспорта</returns>
    public IReadOnlyList<Visa> GetVisas(int passport_id)
    {
        return unitOfWork.Visas.GetByPassportId(passport_id).ToList();
    }

    public BusinessLogic(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public void Dispose() => unitOfWork.Dispose();
}
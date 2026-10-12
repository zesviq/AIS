namespace AIS.Core;

public class Logic {

    /// <summary>
    /// Список паспортов, хранящийся в памяти. В будущем будет заменен на базу данных.
    /// </summary>
    private List<Passport> passports = new List<Passport>();

    /// <summary>
    /// Уникальный идентификатор для нового паспорта. В будущем будет заменен на автоинкремент в базе данных.
    /// </summary>
    private int nextId = 0;

    /// <summary>
    /// Возвращает список всех паспортов, хранящихся в памяти. В будущем будет заменен на запрос к базе данных.
    /// </summary>
    /// <returns>Список паспортов</returns>
    public List<Passport> GetPassports()
    {
        return passports;
    }

    /// <summary>
    /// Возвращает паспорт по его уникальному идентификатору. В будущем будет заменен на запрос к базе данных.
    /// </summary>
    /// <param name="id">Уникальный идентификатор паспорта</param>
    /// <returns>Экземпляр паспорта или null, если не найден</returns>
    public Passport? GetPassport(int id)
    {
        return passports.Where(p => p.ID == id).FirstOrDefault();
    }

    /// <summary>
    /// Создает новый паспорт и добавляет его в список паспортов. ID паспорта будет присвоен автоматически.
    /// </summary>
    /// <param name="passport">Экземпляр паспорта</param>
    /// <returns></returns>
    public Passport CreatePassport(Passport passport)
    {
        passport.ID = nextId;
        passports.Add(passport);
        nextId++;
        return passport;
    }

    /// <summary>
    /// Удаляет паспорт из списка паспортов.
    /// </summary>
    /// <param name="id">Уникальный идентификатор паспорта</param>
    /// <returns></returns>
    public bool DeletePassport(int id)
    {
        var passport = passports.FirstOrDefault(p => p.Id == id);
        if (passport != null)
        {
            passports.Remove(passport);
            return true;
        }
        return false;
    }

    /// <summary>
    /// Обновляет паспорт в списке паспортов. Требует полностью нового объекта.
    /// </summary>
    /// <param name="id">Уникальный идентификатор паспорта в списке паспортов (в будущем и БД)</param>
    /// <param name="updatedPassport">Экземпляр паспорта, который будет вставлен заместо старого.</param>
    /// <returns>Экземпляр паспорта из списка со своим ID в случае, если он существует. Иначе Null.</returns>
    public Passport? UpdatePassport(int id, Passport updatedPassport)
    {
        var index = passports.FindIndex(p => p.Id == id);

        if (index == -1)
            return null;

        updatedPassport.Id = id;
        passports[index] = updatedPassport;

        return updatedPassport;
    }
}
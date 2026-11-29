using ReversiSait.Models;

namespace ReversiSait.Repositories;

public class UserRepository : Repository<User>
{
    public User? FindByLogin(string login) => Orm.Where("login", login).FirstOrDefault();
}

public class DocSectionRepository : Repository<DocSection>
{
    public List<DocSection> GetOrdered() => Orm.GetAll().OrderBy(s => s.SortOrder).ToList();
}

public class CommentRepository : Repository<Comment>
{
    public List<Comment> GetBySection(int sectionId) => Orm.Where("section_id", sectionId);
}

public class MatchRepository : Repository<Match>
{
    public List<Match> GetRecent() => Orm.GetAll().OrderByDescending(m => m.Id).Take(10).ToList();

    public Match? FindByCode(string code) => Orm.Where("code", code).FirstOrDefault();
}

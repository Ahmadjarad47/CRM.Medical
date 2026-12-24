using System.Linq.Expressions;

namespace CRM.Medical.Application.Authorization;

public interface IAccessPolicyExpressionCompiler
{
    Expression<Func<TEntity, bool>> Compile<TEntity>(AccessConditionNode? condition, CurrentSubjectContext subject);
}

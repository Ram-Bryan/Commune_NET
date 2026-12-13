using ApjCore.Bean;

namespace commune;

public static class ModeleCommuneFactory
{
    public static ClassMAPTable Creer(string nomComplet)
    {
        Type type = typeof(ModeleCommuneFactory).Assembly.GetType(nomComplet, false, false);
        if (type == null || !typeof(ClassMAPTable).IsAssignableFrom(type) || type.IsAbstract
            || type.GetConstructor(Type.EmptyTypes) == null)
            throw new InvalidOperationException("Classe APJ non autorisée : " + nomComplet);

        return (ClassMAPTable)Activator.CreateInstance(type);
    }
}
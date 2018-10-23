using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.TableMapping
{
    //internal class DbMapping
    //{
    //    private DbContext _context;
    //    private MetadataWorkspace _metadataWorkspace;
    //    EntityContainer _codeFirstEntityContainer;
    //    public DbMapping(DbContext context)
    //    {
    //        _context = context;

    //        var objectContext = ((IObjectContextAdapter)context).ObjectContext;
    //        _metadataWorkspace = objectContext.MetadataWorkspace;

    //        _codeFirstEntityContainer = _metadataWorkspace.GetEntityContainer("CodeFirstDatabase", DataSpace.SSpace);

    //        MapDb();
    //    }

    //    private void MapDb()
    //    {
    //        ExtractTableColumnEdmMembers();

    //        List<EntityType> tables =
    //          _metadataWorkspace
    //            .GetItems(DataSpace.OCSpace)
    //            .Select(x => x.GetPrivateFieldValue("EdmItem") as EntityType)
    //            .Where(x => x != null)
    //            .ToList();

    //        foreach (var table in tables)
    //        {
    //            MapTable(table);
    //        }
    //    }

    //    private void MapTable(EntityType tableEdmType)
    //    {
    //        string identity = tableEdmType.FullName;
    //        EdmType baseEdmType = tableEdmType;
    //        EntitySet storageEntitySet = null;

    //        while (!_codeFirstEntityContainer.TryGetEntitySetByName(baseEdmType.Name, false, out storageEntitySet))
    //        {
    //            if (baseEdmType.BaseType == null) break;
    //            baseEdmType = baseEdmType.BaseType;
    //        }
    //        if (storageEntitySet == null) return;

    //        var tableName = (string)storageEntitySet.MetadataProperties["Table"].Value;
    //        var schemaName = (string)storageEntitySet.MetadataProperties["Schema"].Value;

    //        var tableMapping = new TableMapping(identity, schemaName, tableName);
    //        _tableMappings.Add(identity, tableMapping);
    //        _primaryKeysMapping.Add(identity, storageEntitySet.ElementType.KeyMembers.Select(x => x.Name).ToList());

    //        foreach (var prop in storageEntitySet.ElementType.Properties)
    //        {
    //            MapColumn(identity, _tableMappings[identity], prop);
    //        }
    //    }
    //}
}

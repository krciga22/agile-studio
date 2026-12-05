
using AgileStudioServerTest.Data;
using AgileStudioServerTest.IntegrationTests;
using Microsoft.EntityFrameworkCore;

[assembly: AssemblyFixture<AgileStudioServerTest.Core.Fixtures.AssemblyFixture>()]

namespace AgileStudioServerTest.Core.Fixtures
{
    public sealed class AssemblyFixture : IDisposable
    {
        private readonly DBTestContainer _dBTestContainer;

        public AssemblyFixture()
        {
            _dBTestContainer = DBTestContainer.GetInstance();
            _dBTestContainer.Start();

            try
            {
                using var dbContext = TestDBContextFactory.Create();
                dbContext.Database.Migrate();
            }
            catch
            {
                _dBTestContainer.Stop();
                throw;
            }
        }

        public void Dispose()
        {
            if (_dBTestContainer.IsStarted())
            {
                _dBTestContainer.Stop();
            }
        }
    }
}

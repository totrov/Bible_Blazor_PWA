using Bible_Blazer_PWA.DomainObjects;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bible_Blazer_PWA.DataSources
{
    public class VersesProvider
    {
        private readonly BibleService bible;

        internal IEnumerable<BibleReference> BibleReferences { get; }

        public VersesProvider(IEnumerable<BibleReference> references, BibleService bible)
        {
            BibleReferences = references;
            this.bible = bible;
        }

        public Task<IEnumerable<BibleService.VersesView>> GetVersesAsync(BibleReference reference)
            => bible.GetVersesFromReference(reference);
    }
}

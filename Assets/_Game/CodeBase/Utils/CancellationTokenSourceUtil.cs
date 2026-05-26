using System.Threading;

namespace CodeBase.Utils
{
    public static class CancellationTokenSourceUtil
    {
        public static void Release(CancellationTokenSource cancellationTokenSource)
        {
            if (cancellationTokenSource == null)
            {
                return;
            }

            cancellationTokenSource.Cancel();
            cancellationTokenSource.Dispose();
        }

        public static void ReleaseAndRenew(ref CancellationTokenSource cancellationTokenSource)
        {
            Release(cancellationTokenSource);

            cancellationTokenSource = new CancellationTokenSource();
        }

        public static void ReleaseAndNullify(ref CancellationTokenSource cancellationTokenSource)
        {
            Release(cancellationTokenSource);

            cancellationTokenSource = null;
        }
    }
}
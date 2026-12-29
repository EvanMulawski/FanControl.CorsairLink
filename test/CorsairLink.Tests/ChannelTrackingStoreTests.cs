namespace CorsairLink.Tests
{
    [TestClass]
    public sealed class ChannelTrackingStoreTests
    {
        [TestMethod]
        public void ApplyChanges_Should_UpdateStore_When_QueueHasItems()
        {
            // Arrange
            var store = new ChannelTrackingStore();
            store[1] = 10;
            store[2] = 20;

            // Act
            var result = store.ApplyChanges();

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(10, store[1]);
            Assert.AreEqual(20, store[2]);
        }

        [TestMethod]
        public void ApplyChanges_Should_NotUpdateStore_When_QueueIsEmpty()
        {
            // Arrange
            var store = new ChannelTrackingStore();

            // Act
            var result = store.ApplyChanges();

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void ApplyChanges_Should_UpdateStore_When_QueueHasItemsAfterChangesApplied()
        {
            // Arrange
            var store = new ChannelTrackingStore();
            store[1] = 10;
            store[2] = 20;
            _ = store.ApplyChanges();
            store[1] = 0;

            // Act
            var result = store.ApplyChanges();

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(0, store[1]);
            Assert.AreEqual(20, store[2]);
        }

        [TestMethod]
        public void ApplyChanges_Should_NotUpdateStore_When_QueueHasItemsNotYetApplied()
        {
            // Arrange
            var store = new ChannelTrackingStore();
            store[1] = 10;
            store[2] = 20;
            _ = store.ApplyChanges();

            // Act
            store[1] = 0;

            // Assert
            Assert.AreEqual(10, store[1]);
            Assert.AreEqual(20, store[2]);
        }

        [TestMethod]
        public void ApplyChanges_Should_NotUpdateStore_When_QueueDoesNotChangeCurrentValues()
        {
            // Arrange
            var store = new ChannelTrackingStore();
            store[1] = 10;
            store[2] = 20;
            _ = store.ApplyChanges();
            store[1] = 10;

            // Act
            var result = store.ApplyChanges();

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void ApplyChanges_Should_ReturnTrueOnce_When_MarkedDirty()
        {
            // Arrange
            var store = new ChannelTrackingStore();
            store[1] = 10;
            _ = store.ApplyChanges();
            store.MarkDirty();

            // Act
            var first = store.ApplyChanges();
            var second = store.ApplyChanges();

            // Assert
            Assert.IsTrue(first);
            Assert.IsFalse(second);
            Assert.AreEqual(10, store[1]);
        }

        [TestMethod]
        public void ApplyChanges_Should_ReturnFalse_When_MarkedDirtyWithoutValues()
        {
            // Arrange
            var store = new ChannelTrackingStore();
            store.MarkDirty();

            // Act
            var result = store.ApplyChanges();

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Clear_Should_ClearDirtyMark()
        {
            // Arrange
            var store = new ChannelTrackingStore();
            store[1] = 10;
            _ = store.ApplyChanges();
            store.MarkDirty();

            // Act
            store.Clear();
            var result = store.ApplyChanges();

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Clear_Should_ClearQueueAndStore()
        {
            // Arrange
            var store = new ChannelTrackingStore();
            store[1] = 10;
            store[2] = 20;

            // Act
            store.Clear();

            // Assert
            Assert.IsEmpty(store.Channels);
            Assert.AreEqual(0, store.QueueLength);
        }
    }
}

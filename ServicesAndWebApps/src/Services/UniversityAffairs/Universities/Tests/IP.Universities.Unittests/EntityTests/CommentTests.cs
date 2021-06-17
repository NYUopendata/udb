using System;
using IP.Universities.Domain.AggregateModels.Shared;
using Xunit;

namespace IP.Universities.Unittests.EntityTests
{
    public class CommentTests
    {
        [Theory]
        [Trait("comment","new")]
        [InlineData("測試")]
        public void test_new_comment(string comment)
        {
            //Given
            var content = Comment.FromString(comment);
            //When
            content.Validate();
            //Then
            Assert.Equal(comment, content);
        }

        [Fact]
        [Trait("comment","no_comment")]
        public void test_default_value_when_no_comment()
        {
            //Given
            var content = Comment.NoComment();
            //When
            content.Validate();
            //Then
            Assert.Equal("無", content);
        }

        [Theory]
        [Trait("comment","null")]
        [InlineData("")]
        [InlineData(null)]
        public void test_throw_when_comment_is_null(string comment)
        {
            //Given
            var content = Comment.FromString(comment);
            Action error = () => content.Validate();
            //When
            var ex = Assert.Throws<ArgumentNullException>(error);
            //Then
            Assert.Contains("Comment cannot be null", ex.Message);
        }

        [Fact]
        [Trait("comment","default_limit")]
        public void test_throw_when_comment_length_over_the_default_limit()
        {
            //Given
            var overDefaultLength = Comment.FromString("隨著大數據、雲端運算、容器化應用的落實，基於Linux的運行維護也面臨新的挑戰");
            Action error = () => overDefaultLength.Validate();
            //When
            var ex = Assert.Throws<ArgumentOutOfRangeException>(error);
            //Then
            Assert.Contains("Comment cannot be over limit length", ex.Message);
        }

        [Theory]
        [Trait("comment","custom_limit")]
        [InlineData("abcdef",5)]
        [InlineData("ab",1)]
        public void test_throw_when_comment_length_over_the_custom_limit(string content,int limit)
        {
             //Given
            var overDefaultLength = Comment.FromString(content,limit);
            Action error = () => overDefaultLength.Validate();
            //When
            var ex = Assert.Throws<ArgumentOutOfRangeException>(error);
            //Then
            Assert.Contains("Comment cannot be over limit length", ex.Message);
        }

        [Fact]
        [Trait("comment","length")]
        public void test_throw_when_custom_limit_less_than_0()
        {
             //Given
            var overDefaultLength = Comment.FromString("content",-1);
            Action error = () => overDefaultLength.Validate();
            //When
            var ex = Assert.Throws<ArgumentOutOfRangeException>(error);
            //Then
            Assert.Contains("Limit cannot be less then 0", ex.Message);
        }

        [Fact]
        [Trait("comment","wrong")]
        public void test_throw_when_comment_has_invalid_charasters()
        {
            //Given
            var wrong = Comment.FromString("?");
            Action error = () => wrong.Validate();
            //When
            var ex = Assert.Throws<ArgumentException>(error);
            //Then
            Assert.Contains("Comment contain invalid charaters", ex.Message);
        }
    }
}
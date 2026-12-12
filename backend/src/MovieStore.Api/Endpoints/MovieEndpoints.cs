using Mediator;
using Microsoft.AspNetCore.Mvc;
using MovieStore.Api.Extensions;
using MovieStore.Application.Features.Movies.CQRS.Command;
using MovieStore.Application.Features.Movies.CQRS.Queries.GetMovieDetails;
using MovieStore.Application.Features.Movies.CQRS.Queries.GetMovies;
using MovieStore.Application.Features.Movies.Requests;

namespace MovieStore.Api.Endpoints
{
    public static class MovieEndpoints
    {
        public static RouteGroupBuilder MapMovieEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/movies")
                .WithTags("Movies");

            // Endpoint: GET api/movies
            group.MapGet("/", GetMovies);

            // Endpoint: GET api/movies/[idOrSlug]
            group.MapGet("{idOrSlug}", GetMovieDetails);

            // Endpoint: POST api/movies
            group.MapPost("/", CreateMovie)
                .RequireAuthorization();

            return group;
        }

        // Handles: GET api/movies
        private async static Task<IResult> GetMovies(
            [FromServices] ISender sender,
            CancellationToken cancellationToken)
        {
            var movies = await sender.Send(
                new GetMoviesQuery(), cancellationToken);

            return Results.Ok(movies);
        }

        // Handles: GET api/movies/[idOrSlug]
        private async static Task<IResult> GetMovieDetails(
            string idOrSlug,
            [FromServices] ISender sender,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(
                new GetMovieDetailsQuery(idOrSlug), cancellationToken);

            if (result.IsError)
                return result.Errors.ToFail();

            return Results.Ok(result.Value);
        }

        // Handles: POST api/movies
        private async static Task<IResult> CreateMovie(
            [FromBody] CreateMovieRequest request,
            ISender sender,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(
                new CreateMovieCommand(request), cancellationToken);

            // If any error occured, return structured error response
            if (result.IsError)
                return result.Errors.ToFail();

            // This will return the created movie with a strctured json
            return result.ToCreated(
                $"/api/movies/{result.Value}",
                "Movie created successfully.");
        }
    }
}

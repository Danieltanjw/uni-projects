from flask import session
import logging
from flask_pymongo import PyMongo, ASCENDING, DESCENDING
from bson.objectid import ObjectId
import pprint
from collections import Counter
import math
import datetime
import itertools


def retrieveHotelsFilter(mongo, area, start_date, end_date, amenities):
    hotelData = {}

    amenity_ids = [id['_id'] for id in mongo.db.amenities.find(
        {'amenity_name': {'$in': amenities}}, {'_id': -1})]

    results = \
        mongo.db.customers.aggregate([{
            '$project': {
                'reservations': {
                    '$filter': {
                        'input': '$reservations',
                        'as': 'res',
                        'cond': {
                            '$or': [
                                {'$and': [{'$gte': [start_date, '$$res.start_date']},
                                          {'$lte': [start_date, '$$res.end_date']}]},
                                {'$and': [{'$gte': [end_date, '$$res.start_date']},
                                          {'$lte': [end_date, '$$res.end_date']}]}
                            ]
                        }
                    }
                }
            }
        }
        ])

    room_ids = []
    for result in results:
        for res in result['reservations']:
            room_ids += res['room_ids']

    pipeline = [
        {'$project': {
            'rooms': {
                '$filter': {
                    'input': '$rooms',
                    'as': 'room',
                    'cond': {
                        '$and': [
                            {'$setIsSubset': [
                                amenity_ids, '$$room.amenity_ids']},
                            {'$not': [{'$in': ['$$room._id', room_ids]}]}
                        ]
                    }
                }
            }
        }
        }
    ]

    if not area == 'All':
        pipeline.insert(0, {'$match': {'hotel_area': area.upper()}})

    results = mongo.db.hotels.aggregate(pipeline)
    dictOfAmens = mongo.db.amenities.find()

    amenDict = {}
    for amen in dictOfAmens:
        amenDict[amen['_id']] = amen['amenity_name']

    # print(amenDict)

    for result in results:
        # print("---------------------------------------------------------------------------------------------------")
        hotelDetails = mongo.db.hotels.find_one({
            '_id': result['_id']
        }, {
            'hotel_addr': 1,
            'hotel_area': 1,
            'hotel_contact': 1,
            'hotel_email': 1,
            'hotel_image': 1,
            'hotel_name': 1
        })
        hotelDetails['hotel_id'] = result['_id']
        result['hotel_details'] = hotelDetails
        roomCountDict = dict(Counter(room['type']
                                     for room in result["rooms"]))

        for room in result['rooms']:
            del room['_id']
        result['rooms'] = [i for n, i in enumerate(
            result['rooms']) if i not in result['rooms'][n + 1:]]

        for roomType in result['rooms']:
            roomType['bestprice'] = roomType['price']
            del roomType['price']

            if roomType['type'] == 'single':
                roomType['roomCount'] = roomCountDict['single']
            elif roomType['type'] == 'double':
                roomType['roomCount'] = roomCountDict['double']
            elif roomType['type'] == 'tripple':
                roomType['roomCount'] = roomCountDict['tripple']
            elif roomType['type'] == 'quad':
                roomType['roomCount'] = roomCountDict['quad']

            concatedAmensList = []
            for amenID in roomType['amenity_ids']:
                if amenID in amenDict:
                    concatedAmensList.append(amenDict[amenID])

            concatedAmens = ', '.join(concatedAmensList)
            # print(concatedAmens)
            roomType['amenities'] = concatedAmens

        # pprint.pprint(result)
        sortedRooms = sorted(result['rooms'], key=lambda i: i['bestprice'])

        if len(sortedRooms) != 0:
            # print("---------------------------------------------------------------------------------------------------")
            # pprint.pprint(sortedRooms)
            hotelData[result['_id']] = [
                result['hotel_details'], sortedRooms]

    # for item in hotelData:
    #     print("---------------------------------------------------------------------------------------------------")
    #     print(hotelData[item])

    return hotelData


def getListOfRatings(mongo):
    ratings = []
    for data in mongo.db.customers.aggregate([
        {"$unwind": "$reviews"}, {"$group": {
            "_id": "$reviews.hotel_id", "ratings": {"$avg": "$reviews.rev_rating"}}}]):
        rating = data
        data['ratings'] = math.ceil((data['ratings']))
        rating.update(mongo.db.hotels.find_one(
            {"_id": ObjectId(data['_id'])}, {"hotel_name": 1, "_id": 0}))
        rating['review_hotel_name'] = rating['hotel_name']
        ratings.append(rating)
    return ratings


def getListOfAmenities(mongo):
    amenities = mongo.db.amenities.find({}, {"amenity_name": 1, "_id": 0})
    amenArray = []
    for amen in amenities:
        amenArray.append(amen)
    # print(amenArray)
    return amenArray


def getListOfBusyPeriod(mongo):
    busy_period = []
    test = {}
    monthArray = ["January", "February", "March", "April", "May", "June",
                  "July", "August", "September", "October", "November", "December"]

    data = mongo.db.customers.aggregate([
        {"$unwind": "$res_history"},
        {"$sort": {"res_history.start_date": 1}},
        {"$group":
         {
             "_id": {"month": {'$month': {'$dateFromString': {'dateString': {'$substr': ["$res_history.start_date", 0, 10]}}}}, "ho_id": "$res_history.hotel_id"},
             "entries": {'$push': "$res_history.pax"}
         }
         }, {
             '$group': {
                 '_id': '$_id.ho_id',
                 'crowd': {
                     '$push': {
                         'month': '$_id.month',
                         'count': {'$sum': '$entries'}
                     }
                 }
             }
        },
        {"$project": {"_id": 0, "ho_id": "$_id", 'crowd': '$crowd'}}
    ])

    for d in data:
        hotel_id = d['ho_id']
        for crowdCount in d['crowd']:
            tempDict = {}
            tempDict['ho_id'] = hotel_id
            tempDict['month'] = monthArray[crowdCount['month']-1]
            tempDict['crowd'] = crowdCount['count']
            busy_period.append(tempDict)
            pprint.pprint(d)



    return busy_period


def getListOfHotels(mongo):
    hotel = []
    for data in mongo.db.hotels.find():
        hotel.append(ObjectId(data['_id']))
    return hotel


def getListOfReviews(mongo, hotel_id):
    reviews = []

    for data in mongo.db.customers.aggregate([
        {"$unwind": "$reviews"},
        {'$sort': {'reviews.date_reviewed': DESCENDING}},
        {"$project": {
            "_id": "$reviews._id",
            "date_reviewed": "$reviews.date_reviewed",
            "rev_rating": "$reviews.rev_rating",
            "hotel_id": "$reviews.hotel_id",
            "rev_comment": "$reviews.rev_comment"
        }}
    ]):
        if ObjectId(hotel_id) == ObjectId(data['hotel_id']):
            data['comments'] = data['rev_comment']
            del data['rev_comment']
            data['ratings'] = data['rev_rating']
            del data['rev_rating']
            data['reviewed_date'] = data['date_reviewed']
            del data['date_reviewed']
            data['reviewed_date'] = data['reviewed_date'].replace(
                ',', '')
            startDate = datetime.datetime.strptime(
                data['reviewed_date'], '%Y-%m-%d %H:%M:%S')
            data['reviewed_date'] = startDate.strftime("%x")
            reviews.append(data)

    return reviews


def getLatestTenReviews(mongo):
    allReviews = []

    data = mongo.db.customers.aggregate([
        {"$unwind": "$reviews"},
        {'$sort': {'reviews.date_reviewed': DESCENDING}},
        {'$limit': 10},
        {"$project": {
            "_id": "$reviews._id",
            "date_reviewed": "$reviews.date_reviewed",
            "rev_rating": "$reviews.rev_rating",
            "hotel_id": "$reviews.hotel_id",
            "rev_comment": "$reviews.rev_comment"
        }}
    ])

    latestTenReviews = []
    for d in data:
        hotelname = mongo.db.hotels.find_one({
            '_id': d['hotel_id']
        }, {
            'hotel_name': 1
        })
        d['hotel_name'] = hotelname['hotel_name']
        latestTenReviews.append(d)

    return latestTenReviews


def getListOfReservationHistory(mongo, userID):
    history = []
    for data in mongo.db.customers.find_one({"_id": ObjectId(userID)})['res_history']:
        reservations = data
        reservations.update(mongo.db.hotels.find_one(
            {"_id": ObjectId(data['hotel_id'])}, {"hotel_name": 1, "_id": 0}))
        history.append(reservations)
    return history


def createReview(mongo, reviewData):
    # Check if account exists in DB
    userID = ObjectId(session["user_id"])
    mongo.db.customers.update_one({"_id": userID}, {"$push": {"reviews": {"rev_comment": reviewData[0], "rev_rating": reviewData[1],
                                                                          "hotel_id": ObjectId(reviewData[2]), "date_reviewed": reviewData[3],
                                                                          "_id": ObjectId()}}})

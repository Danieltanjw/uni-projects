/*
 * Done by: Cheng Zhi Wen
 */
package data_visualisation;

import java.io.IOException;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import org.apache.hadoop.io.DoubleWritable;
import org.apache.hadoop.io.IntWritable;
import org.apache.hadoop.io.Text;
import org.apache.hadoop.mapreduce.Reducer;

 public class TotalCase_popDensity_ratio_Reducer extends Reducer<Text, Text, Text, Text> {
//    DoubleWritable totalCase_divide_popDensity = new DoubleWritable(0);
	private Text totalCase_divide_popDensity_Text = new Text();
    @Override
    public void reduce(Text key, Iterable<Text> values, Reducer<Text, Text, Text, Text>.Context context) throws IOException, InterruptedException {
        for (Text value: values) {
        	totalCase_divide_popDensity_Text.set(value);
        	System.out.println("Reducer = " + value);
        }
        context.write(key, totalCase_divide_popDensity_Text);
    }
}

 /*
public class top_5_UFODataStatsReducer extends Reducer<Text, DoubleWritable, Text, DoubleWritable> {
	public List<Double> list = new ArrayList<Double>();
	public CovidStandardDeviationTuple covidStandardDeviationTuple = new CovidStandardDeviationTuple();
	public void reduce(Text key, Iterable<DoubleWritable> values, Context context) throws IOException, InterruptedException {
		System.out.println("HELLO");
		double sum = 0;
		double count = 0;
		list.clear();
		covidStandardDeviationTuple.setMedian(0);
		covidStandardDeviationTuple.setSd(0);
		
		for (DoubleWritable doubleWritable : values) {
			sum = sum + doubleWritable.get();
			count = count + 1;
			list.add(doubleWritable.get());
		}
		
		Collections.sort(list);
		int length = list.size();
		double median = 0;
		
		if (length == 2) {
			double medianSum = list.get(0) + list.get(1);
			median = medianSum / 2;
		} else if (length % 2 == 0) {
			double medianSum = list.get((length / 2) -1) + list.get(length / 2);
			median = medianSum / 2;
		} else {
			median = list.get(length / 2);
		}
		
		covidStandardDeviationTuple.setMedian(median);
		System.out.println("Median = " + key.toString() + Double.toString(covidStandardDeviationTuple.getMedian()));
		double mean = sum / count;
		double sumOfSquares = 0;
		for (double doubleWritable : list) {
			sumOfSquares += (doubleWritable - mean) * (doubleWritable - mean);
		}
		if (Double.isNaN((double) Math.sqrt(sumOfSquares / (count - 1)))) {
			covidStandardDeviationTuple.setSd(0);
		}
		else {
			covidStandardDeviationTuple.setSd((double) Math.sqrt(sumOfSquares / (count - 1)));
		}
		
		System.out.println("SD = " + key.toString() + Double.toString(covidStandardDeviationTuple.getSd()));
		DoubleWritable converter = new DoubleWritable(0);
		converter.set(covidStandardDeviationTuple.getSd());
		context.write(key, converter);
//		context.write(key, covidStandardDeviationTuple);
		}
}
 */